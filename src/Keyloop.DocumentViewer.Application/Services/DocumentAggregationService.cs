using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using Keyloop.DocumentViewer.Application.DTOs;
using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Application.Observability;
using Keyloop.DocumentViewer.Application.Validators;
using Keyloop.DocumentViewer.Domain.Entities;
using Keyloop.DocumentViewer.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Keyloop.DocumentViewer.Application.Services;

public class DocumentAggregationService
    : IDocumentAggregationService
{
    private readonly ISalesApiClient _salesApiClient;
    private readonly IServiceApiClient _serviceApiClient;
    private readonly ISearchHistoryRepository _repository;

    private readonly ILogger<DocumentAggregationService>
        _logger;

    public DocumentAggregationService(
        ISalesApiClient salesApiClient,
        IServiceApiClient serviceApiClient,
        ISearchHistoryRepository repository,
        ILogger<DocumentAggregationService> logger)
    {
        _salesApiClient = salesApiClient;
        _serviceApiClient = serviceApiClient;
        _repository = repository;
        _logger = logger;
    }

    public async Task<DocumentSearchResponse> SearchAsync(
        DocumentSearchRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        string vin = VinValidator.Normalize(request.Vin);

        if (!VinValidator.IsValid(vin))
        {
            throw new ArgumentException(
                "Invalid vehicle identification number.",
                nameof(request));
        }

        cancellationToken.ThrowIfCancellationRequested();

        using var activity =
            DocumentViewerTracing.ActivitySource.StartActivity(
                "DocumentSearch");

        using var logScope = _logger.BeginScope(
            new Dictionary<string, object?>
            {
                ["TraceId"] =
                    Activity.Current?.TraceId.ToString()
                    ?? "Unavailable"
            });

        DocumentViewerMetrics.RecordSearchStarted();

        var searchedAt = DateTimeOffset.UtcNow;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation(
            "Vehicle document search started.");

        // Start both external operations concurrently.

        var salesTask = FetchDocumentsAsync(
            DocumentSource.Sales,
            token => _salesApiClient.GetDocumentsAsync(
                vin, token),
            cancellationToken);

        var serviceTask = FetchDocumentsAsync(
            DocumentSource.Service,
            token => _serviceApiClient.GetDocumentsAsync(
                vin, token),
            cancellationToken);

        SourceResult[] results = await Task.WhenAll(
            salesTask,
            serviceTask);

        cancellationToken.ThrowIfCancellationRequested();

        // Identify failed external sources.

        var failedSources = results
            .Where(result => !result.IsSuccess)
            .Select(result => result.Source)
            .ToList();

        // Determine the overall search outcome.

        SearchStatus status = failedSources.Count switch
        {
            0 => SearchStatus.Success,
            1 => SearchStatus.PartialSuccess,
            _ => SearchStatus.Failed
        };

        // Aggregate successful documents.
        // Sort by creation date, source and document ID.
        // Use ordinal comparison for culture-independent
        // document identifier ordering.

        var documents = results
            .Where(result => result.IsSuccess)
            .SelectMany(result => result.Documents.Select(
                document => new DocumentDto
                {
                    Id = document.Id,
                    Name = document.Name,
                    Source = result.Source,
                    CreatedAt = document.CreatedAt
                }))
            .OrderByDescending(
                document => document.CreatedAt)
            .ThenBy(document => document.Source)
            .ThenBy(
                document => document.Id,
                StringComparer.Ordinal)
            .ToList();

        // Construct the public API response.

        var response = new DocumentSearchResponse
        {
            Vin = vin,
            Status = status,
            FailedSources = failedSources,
            Documents = documents
        };

        // Construct the search history record.

        var history = new SearchHistory
        {
            Vin = vin,
            SearchedAt = searchedAt,
            TotalDocuments = documents.Count,
            Status = status,
            SalesSucceeded = results[0].IsSuccess,
            ServiceSucceeded = results[1].IsSuccess,
            DurationMs = stopwatch.ElapsedMilliseconds
        };

        // Persist search history.

        using (var databaseActivity =
            DocumentViewerTracing.ActivitySource.StartActivity(
                "PersistSearchHistory"))
        {
            try
            {
                await _repository.AddAsync(
                    history,
                    cancellationToken);

                databaseActivity?.SetStatus(
                    ActivityStatusCode.Ok);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                DocumentViewerMetrics
                    .RecordPersistenceFailure();

                databaseActivity?.SetStatus(
                    ActivityStatusCode.Error);

                _logger.LogError(
                    "Search history persistence failed. " +
                    "Exception type: {ExceptionType}",
                    exception.GetType().Name);
            }
        }

        cancellationToken.ThrowIfCancellationRequested();

        stopwatch.Stop();

        // Record application metrics.

        DocumentViewerMetrics.RecordSearchCompleted(
            status,
            documents.Count,
            stopwatch.Elapsed.TotalMilliseconds);

        // Add tracing information.

        activity?.SetTag(
            "search.status",
            status.ToString());

        activity?.SetTag(
            "search.document_count",
            documents.Count);

        activity?.SetTag(
            "search.failed_source_count",
            failedSources.Count);

        activity?.SetStatus(
            status == SearchStatus.Failed
                ? ActivityStatusCode.Error
                : ActivityStatusCode.Ok);

        _logger.LogInformation(
            "Document search completed. " +
            "Status: {Status}, Documents: {Count}, " +
            "Duration: {DurationMs}ms",
            status,
            documents.Count,
            stopwatch.ElapsedMilliseconds);

        return response;
    }

    private async Task<SourceResult> FetchDocumentsAsync(
        DocumentSource source,
        Func<CancellationToken,
            Task<IReadOnlyList<VehicleDocument>>> fetch,
        CancellationToken cancellationToken)
    {
        using var activity =
            DocumentViewerTracing.ActivitySource.StartActivity(
                "FetchExternalDocuments");

        activity?.SetTag(
            "document.source",
            source.ToString());

        var stopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation(
                "External request started for {Source}",
                source);

            var documents = await fetch(cancellationToken);

            activity?.SetTag(
                "document.count",
                documents.Count);

            activity?.SetStatus(
                ActivityStatusCode.Ok);

            return new SourceResult
            {
                Source = source,
                IsSuccess = true,
                Documents = documents
            };
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Propagate caller cancellation.
            // Do not treat it as an external source failure.

            throw;
        }
        catch (Exception exception) when (
            exception is HttpRequestException
            or TimeoutException
            or OperationCanceledException
            or JsonException)
        {
            // Handle expected external integration failures
            // independently to preserve partial results.

            DocumentViewerMetrics.RecordExternalFailure(
                source);

            activity?.SetStatus(
                ActivityStatusCode.Error);

            activity?.SetTag(
                "error.type",
                exception.GetType().Name);

            _logger.LogWarning(
                "External request failed for {Source}. " +
                "Exception type: {ExceptionType}",
                source,
                exception.GetType().Name);

            return new SourceResult
            {
                Source = source,
                IsSuccess = false,
                ErrorMessage =
                    "External document retrieval failed."
            };
        }
        finally
        {
            stopwatch.Stop();

            DocumentViewerMetrics.RecordExternalOperation(
                source,
                stopwatch.Elapsed.TotalMilliseconds);

            _logger.LogInformation(
                "External operation completed for {Source} " +
                "in {DurationMs}ms",
                source,
                stopwatch.ElapsedMilliseconds);
        }
    }
}

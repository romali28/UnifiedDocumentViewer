using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using Keyloop.DocumentViewer.Application.DTOs;
using Keyloop.DocumentViewer.Application.Interfaces;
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

    private readonly ILogger<DocumentAggregationService> _logger;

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

        var searchedAt = DateTimeOffset.UtcNow;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation(
            "Vehicle document search started.");

        // Start both external API operations concurrently.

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

        // Determine failed sources.

        var failedSources = results
            .Where(result => !result.IsSuccess)
            .Select(result => result.Source)
            .ToList();

        // Determine overall search status.

        SearchStatus status = failedSources.Count switch
        {
            0 => SearchStatus.Success,
            1 => SearchStatus.PartialSuccess,
            _ => SearchStatus.Failed
        };

        // Merge successful results and map them to DTOs.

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
            .OrderByDescending(document => document.CreatedAt)
            .ThenBy(document => document.Source)
            .ThenBy(document => document.Id)
            .ToList();

        var response = new DocumentSearchResponse
        {
            Vin = vin,
            Status = status,
            FailedSources = failedSources,
            Documents = documents
        };

        // Create the search history record.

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

        // Persistence failure should not discard
        // successfully retrieved documents.

        try
        {
            await _repository.AddAsync(
                history,
                cancellationToken);
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                "Search history persistence failed. " +
                "Exception type: {ExceptionType}",
                exception.GetType().Name);
        }

        cancellationToken.ThrowIfCancellationRequested();

        stopwatch.Stop();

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
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation(
                "External request started for {Source}",
                source);

            var documents = await fetch(cancellationToken);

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
            throw;
        }
        catch (Exception exception) when (
            exception is HttpRequestException
            or TimeoutException
            or OperationCanceledException
            or JsonException)
        {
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

            _logger.LogInformation(
                "External operation completed for {Source} " +
                "in {DurationMs}ms",
                source,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
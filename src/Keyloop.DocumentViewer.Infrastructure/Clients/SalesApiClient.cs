using System.Net.Http.Json;
using System.Text.Json;
using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Domain.Entities;
using Keyloop.DocumentViewer.Domain.Enums;
using Keyloop.DocumentViewer.Infrastructure.Configuration;
using Keyloop.DocumentViewer.Infrastructure.Models;
using Microsoft.Extensions.Options;
using Polly.Timeout;
namespace Keyloop.DocumentViewer.Infrastructure.Clients;

public class SalesApiClient : ISalesApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ExternalApiOptions _settings;

    public SalesApiClient(
        HttpClient httpClient,
        IOptions<ExternalApiSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value.Sales;
    }

    public async Task<IReadOnlyList<VehicleDocument>>
        GetDocumentsAsync(
            string vin,
            CancellationToken cancellationToken)

    {
        string endpoint =
            $"api/sales/documents/{Uri.EscapeDataString(vin)}" +
            $"?mode={Uri.EscapeDataString(_settings.Mode)}";

        using var response = await SendRequestAsync(
    endpoint,
    cancellationToken);

        response.EnsureSuccessStatusCode();

        var externalDocuments =
            await response.Content.ReadFromJsonAsync<
                List<ExternalDocumentResponse>>(
                    cancellationToken: cancellationToken);

        if (externalDocuments is null)
        {
            throw new JsonException(
                "Sales API returned an invalid document response.");
        }

        if (externalDocuments.Any(document =>
            document is null ||
            string.IsNullOrWhiteSpace(document.Id) ||
            string.IsNullOrWhiteSpace(document.Name) ||
            !string.Equals(
                document.Vin,
                vin,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new JsonException(
                "Sales API returned invalid document data.");
        }

        return externalDocuments
            .Select(document => new VehicleDocument
            {
                Id = document.Id,
                Vin = vin,
                Name = document.Name,
                Source = DocumentSource.Sales,
                CreatedAt = document.CreatedAt
            })
            .ToList();
    }
    private async Task<HttpResponseMessage> SendRequestAsync(
    string endpoint,
    CancellationToken cancellationToken)
{
    try
    {
        return await _httpClient.GetAsync(
            endpoint,
            cancellationToken);
    }
    catch (TimeoutRejectedException exception)
    {
        cancellationToken.ThrowIfCancellationRequested();

        throw new TimeoutException(
            "Sales API request exceeded its timeout.",
            exception);
    }
}
}
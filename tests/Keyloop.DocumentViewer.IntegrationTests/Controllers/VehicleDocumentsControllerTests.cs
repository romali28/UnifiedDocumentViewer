using System.Net;
using System.Text.Json;
using Keyloop.DocumentViewer.Domain.Entities;
using Keyloop.DocumentViewer.Domain.Enums;
using Keyloop.DocumentViewer.IntegrationTests.Factories;
using Microsoft.AspNetCore.Mvc.Testing;
using Moq;
using Xunit;

namespace Keyloop.DocumentViewer.IntegrationTests.Controllers;

public class VehicleDocumentsControllerTests : IDisposable
{
    private const string ValidVin =
        CustomWebApplicationFactory.ValidVin;

    private const string UnknownVin =
        CustomWebApplicationFactory.UnknownVin;

    private readonly CustomWebApplicationFactory _factory;

    private readonly HttpClient _client;

    public VehicleDocumentsControllerTests()
    {
        _factory = new CustomWebApplicationFactory();

        _client = _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
    }

    // Helper: Build the document search endpoint.

    private static string GetEndpoint(string vin)
    {
        return $"/api/vehicles/{Uri.EscapeDataString(vin)}/documents";
    }

    // Helper: Read the actual HTTP JSON response.

    private static async Task<JsonElement> ReadJsonAsync(
        HttpResponseMessage response)
    {
        string content =
            await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(content);

        return document.RootElement.Clone();
    }

    // Test 01: Successful unified search.

    [Fact]
    public async Task GetDocuments_WhenVinIsValid_ReturnsOk()
    {
        // Arrange

        string endpoint = GetEndpoint(ValidVin);

        // Act

        using var response =
            await _client.GetAsync(endpoint);

        // Assert

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        Assert.Equal(
            ValidVin,
            json.GetProperty("vin").GetString());

        Assert.Equal(
            "Success",
            json.GetProperty("status").GetString());

        Assert.Equal(
            6,
            json.GetProperty("totalDocuments").GetInt32());

        Assert.False(
            json.GetProperty("isPartialResult").GetBoolean());

        Assert.Equal(
            0,
            json.GetProperty("failedSources").GetArrayLength());

        Assert.Equal(
            6,
            json.GetProperty("documents").GetArrayLength());
    }

    // Test 02: Source identification.

    [Fact]
    public async Task GetDocuments_ReturnsCorrectDocumentSources()
    {
        using var response = await _client.GetAsync(
            GetEndpoint(ValidVin));

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        var documents = json
            .GetProperty("documents")
            .EnumerateArray()
            .ToArray();

        Assert.Equal(
            3,
            documents.Count(document =>
                document.GetProperty("source")
                    .GetString() == "Sales"));

        Assert.Equal(
            3,
            documents.Count(document =>
                document.GetProperty("source")
                    .GetString() == "Service"));

        Assert.All(documents, document =>
        {
            string? id =
                document.GetProperty("id").GetString();

            string? source =
                document.GetProperty("source").GetString();

            Assert.NotNull(id);

            if (id.StartsWith("SAL-"))
            {
                Assert.Equal("Sales", source);
            }
            else
            {
                Assert.StartsWith("SER-", id);

                Assert.Equal("Service", source);
            }
        });
    }

    // Test 03: Document sorting.

    [Fact]
    public async Task GetDocuments_ReturnsDocumentsNewestFirst()
    {
        using var response = await _client.GetAsync(
            GetEndpoint(ValidVin));

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        var actualIds = json
            .GetProperty("documents")
            .EnumerateArray()
            .Select(document =>
                document.GetProperty("id").GetString())
            .ToArray();

        var expectedIds = new[]
        {
            "SER-003",
            "SER-002",
            "SER-001",
            "SAL-003",
            "SAL-002",
            "SAL-001"
        };

        Assert.Equal(expectedIds, actualIds);
    }

    // Test 04: Lowercase VIN normalization.

    [Fact]
    public async Task GetDocuments_WhenVinIsLowercase_NormalizesVin()
    {
        string lowercaseVin =
            ValidVin.ToLowerInvariant();

        using var response = await _client.GetAsync(
            GetEndpoint(lowercaseVin));

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        Assert.Equal(
            ValidVin,
            json.GetProperty("vin").GetString());

        Assert.Equal(
            6,
            json.GetProperty("totalDocuments").GetInt32());

        _factory.SalesApiMock.Verify(
            client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()),
            Times.Once);

        _factory.ServiceApiMock.Verify(
            client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Test 05: Invalid VIN length.

    [Fact]
    public async Task GetDocuments_WhenVinLengthIsInvalid_ReturnsBadRequest()
    {
        using var response = await _client.GetAsync(
            GetEndpoint("ABC123"));

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        Assert.Equal(
            400,
            json.GetProperty("status").GetInt32());

        Assert.Equal(
            "Invalid VIN",
            json.GetProperty("title").GetString());

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        VerifyNoDependencyCalls();
    }

    // Test 06: Prohibited VIN character.

    [Fact]
    public async Task GetDocuments_WhenVinContainsProhibitedCharacter_ReturnsBadRequest()
    {
        const string invalidVin =
            "1HGCM82633I004352";

        using var response = await _client.GetAsync(
            GetEndpoint(invalidVin));

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        Assert.Equal(
            400,
            json.GetProperty("status").GetInt32());

        VerifyNoDependencyCalls();
    }

    // Test 07: Unknown vehicle.

    [Fact]
    public async Task GetDocuments_WhenVehicleIsUnknown_ReturnsEmptySuccessfulResponse()
    {
        using var response = await _client.GetAsync(
            GetEndpoint(UnknownVin));

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        Assert.Equal(
            "Success",
            json.GetProperty("status").GetString());

        Assert.Equal(
            0,
            json.GetProperty("totalDocuments").GetInt32());

        Assert.Equal(
            0,
            json.GetProperty("documents").GetArrayLength());

        Assert.Equal(
            0,
            json.GetProperty("failedSources").GetArrayLength());

        Assert.False(
            json.GetProperty("isPartialResult").GetBoolean());
    }

    // Test 08: Sales API fails.

    [Fact]
    public async Task GetDocuments_WhenSalesApiFails_ReturnsPartialSuccess()
    {
        _factory.SalesApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new HttpRequestException(
                    "Sales API unavailable"));

        using var response = await _client.GetAsync(
            GetEndpoint(ValidVin));

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        Assert.Equal(
            "PartialSuccess",
            json.GetProperty("status").GetString());

        Assert.True(
            json.GetProperty("isPartialResult").GetBoolean());

        Assert.Equal(
            3,
            json.GetProperty("totalDocuments").GetInt32());

        var failedSources = json
            .GetProperty("failedSources")
            .EnumerateArray()
            .Select(source => source.GetString());

        Assert.Equal(
            "Sales",
            Assert.Single(failedSources));

        Assert.All(
            json.GetProperty("documents").EnumerateArray(),
            document => Assert.Equal(
                "Service",
                document.GetProperty("source").GetString()));
    }

    // Test 09: Service API fails.

    [Fact]
    public async Task GetDocuments_WhenServiceApiFails_ReturnsPartialSuccess()
    {
        _factory.ServiceApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new HttpRequestException(
                    "Service API unavailable"));

        using var response = await _client.GetAsync(
            GetEndpoint(ValidVin));

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        Assert.Equal(
            "PartialSuccess",
            json.GetProperty("status").GetString());

        Assert.True(
            json.GetProperty("isPartialResult").GetBoolean());

        Assert.Equal(
            3,
            json.GetProperty("totalDocuments").GetInt32());

        var failedSources = json
            .GetProperty("failedSources")
            .EnumerateArray()
            .Select(source => source.GetString());

        Assert.Equal(
            "Service",
            Assert.Single(failedSources));

        Assert.All(
            json.GetProperty("documents").EnumerateArray(),
            document => Assert.Equal(
                "Sales",
                document.GetProperty("source").GetString()));
    }

    // Test 10: Both external APIs fail.

    [Fact]
    public async Task GetDocuments_WhenBothApisFail_ReturnsServiceUnavailable()
    {
        _factory.SalesApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new HttpRequestException(
                    "Sales API unavailable"));

        _factory.ServiceApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new HttpRequestException(
                    "Service API unavailable"));

        using var response = await _client.GetAsync(
            GetEndpoint(ValidVin));

        Assert.Equal(
            HttpStatusCode.ServiceUnavailable,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        Assert.Equal(
            "Failed",
            json.GetProperty("status").GetString());

        Assert.Equal(
            0,
            json.GetProperty("totalDocuments").GetInt32());

        Assert.Equal(
            0,
            json.GetProperty("documents").GetArrayLength());

        Assert.False(
            json.GetProperty("isPartialResult").GetBoolean());

        var failedSources = json
            .GetProperty("failedSources")
            .EnumerateArray()
            .Select(source => source.GetString())
            .ToArray();

        Assert.Equal(2, failedSources.Length);

        Assert.Contains("Sales", failedSources);

        Assert.Contains("Service", failedSources);
    }

    // Test 11: Simulated external timeout.

    [Fact]
    public async Task GetDocuments_WhenSalesApiTimesOut_ReturnsPartialSuccess()
    {
        _factory.SalesApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new TimeoutException(
                    "Sales API timeout"));

        using var response = await _client.GetAsync(
            GetEndpoint(ValidVin));

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        Assert.Equal(
            "PartialSuccess",
            json.GetProperty("status").GetString());

        Assert.Equal(
            3,
            json.GetProperty("totalDocuments").GetInt32());

        var failedSources = json
            .GetProperty("failedSources")
            .EnumerateArray()
            .Select(source => source.GetString());

        Assert.Equal(
            "Sales",
            Assert.Single(failedSources));
    }

    // Test 12: Persistence failure tolerance.

    [Fact]
    public async Task GetDocuments_WhenPersistenceFails_PreservesDocuments()
    {
        _factory.RepositoryMock
            .Setup(repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new InvalidOperationException(
                    "Database unavailable"));

        using var response = await _client.GetAsync(
            GetEndpoint(ValidVin));

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        Assert.Equal(
            "Success",
            json.GetProperty("status").GetString());

        Assert.Equal(
            6,
            json.GetProperty("totalDocuments").GetInt32());

        Assert.Equal(
            6,
            json.GetProperty("documents").GetArrayLength());

        _factory.RepositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Test 13: Unexpected application exception.

    [Fact]
    public async Task GetDocuments_WhenUnexpectedErrorOccurs_ReturnsInternalServerError()
    {
        using var factory = _factory.WithWebHostBuilder(
            builder =>
            {
                builder.UseSetting(
                    "environment",
                    "Production");
            });

        _factory.SalesApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new InvalidOperationException(
                    "Sensitive internal exception message"));

        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        using var response = await client.GetAsync(
            GetEndpoint(ValidVin));

        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        string content =
            await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain(
            "Sensitive internal exception message",
            content);

        var json = await ReadJsonAsync(response);

        Assert.Equal(
            500,
            json.GetProperty("status").GetInt32());

        _factory.RepositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // Test 14: Basic application health.

    [Fact]
    public async Task HealthEndpoint_ReturnsHealthy()
    {
        using var response =
            await _client.GetAsync("/health");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        string content =
            await response.Content.ReadAsStringAsync();

        Assert.Equal("Healthy", content.Trim());
    }

    // Test 15: OpenAPI documentation.

    [Fact]
    public async Task OpenApiEndpoint_ReturnsApiSpecification()
    {
        using var response =
            await _client.GetAsync("/openapi/v1.json");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var json = await ReadJsonAsync(response);

        Assert.True(
            json.TryGetProperty("openapi", out _));

        var paths = json.GetProperty("paths");

        Assert.True(
            paths.TryGetProperty(
                "/api/vehicles/{vin}/documents",
                out var vehicleEndpoint));

        Assert.True(
            vehicleEndpoint.TryGetProperty(
                "get",
                out _));
    }

    // Test 16: Request correlation header.

    [Fact]
    public async Task GetDocuments_ReturnsTraceIdHeader()
    {
        using var response = await _client.GetAsync(
            GetEndpoint(ValidVin));

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        Assert.True(
            response.Headers.TryGetValues(
                "X-Trace-Id",
                out var traceIds));

        string traceId = Assert.Single(traceIds!);

        Assert.False(
            string.IsNullOrWhiteSpace(traceId));
    }

    // Test 17: Unknown API route.

    [Fact]
    public async Task GetUnknownRoute_ReturnsNotFound()
    {
        using var response =
            await _client.GetAsync(
                "/api/unknown-endpoint");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);

        VerifyNoDependencyCalls();
    }

    // Test 18: Search history interaction.

    [Fact]
    public async Task GetDocuments_WhenSuccessful_AttemptsSearchHistoryPersistence()
    {
        using var response = await _client.GetAsync(
            GetEndpoint(ValidVin));

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        _factory.RepositoryMock.Verify(
            repository => repository.AddAsync(
                It.Is<SearchHistory>(history =>
                    history.Id != Guid.Empty &&
                    history.Vin == ValidVin &&
                    history.TotalDocuments == 6 &&
                    history.Status == SearchStatus.Success &&
                    history.SalesSucceeded &&
                    history.ServiceSucceeded &&
                    history.DurationMs >= 0),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _factory.RepositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Helper: Verify invalid requests do not call
    // external APIs or the repository.

    private void VerifyNoDependencyCalls()
    {
        _factory.SalesApiMock.Verify(
            client => client.GetDocumentsAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _factory.ServiceApiMock.Verify(
            client => client.GetDocumentsAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _factory.RepositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // Release HTTP client and test server resources.

    public void Dispose()
    {
        _client.Dispose();

        _factory.Dispose();
    }
}

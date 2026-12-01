using System.Text.Json;
using Keyloop.DocumentViewer.Application.DTOs;
using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Application.Services;
using Keyloop.DocumentViewer.Domain.Entities;
using Keyloop.DocumentViewer.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Keyloop.DocumentViewer.UnitTests.Services;

public class DocumentAggregationServiceTests
{
    private const string ValidVin =
        "1HGCM82633A004352";

    private readonly Mock<ISalesApiClient>
        _salesApiMock = new();

    private readonly Mock<IServiceApiClient>
        _serviceApiMock = new();

    private readonly Mock<ISearchHistoryRepository>
        _repositoryMock = new();

    private readonly DocumentAggregationService _sut;

    public DocumentAggregationServiceTests()
    {
        _repositoryMock
            .Setup(repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _sut = new DocumentAggregationService(
            _salesApiMock.Object,
            _serviceApiMock.Object,
            _repositoryMock.Object,
            NullLogger<DocumentAggregationService>.Instance);
    }

    private static DocumentSearchRequest CreateRequest(
        string vin = ValidVin)
    {
        return new DocumentSearchRequest
        {
            Vin = vin
        };
    }

    private static VehicleDocument CreateDocument(
        string id,
        string name,
        DocumentSource source,
        int month = 1,
        int day = 1)
    {
        return new VehicleDocument
        {
            Id = id,
            Vin = ValidVin,
            Name = name,
            Source = source,

            CreatedAt = new DateTimeOffset(
                2025, month, day,
                0, 0, 0,
                TimeSpan.Zero)
        };
    }

    private void SetupSales(
        params VehicleDocument[] documents)
    {
        _salesApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                (IReadOnlyList<VehicleDocument>)documents);
    }

    private void SetupService(
        params VehicleDocument[] documents)
    {
        _serviceApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                (IReadOnlyList<VehicleDocument>)documents);
    }

    private void SetupSalesFailure(Exception exception)
    {
        _salesApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);
    }

    private void SetupServiceFailure(Exception exception)
    {
        _serviceApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);
    }

    private void SetupSuccessfulApis()
    {
        SetupSales(
            CreateDocument(
                "SAL-001",
                "Purchase Invoice",
                DocumentSource.Sales));

        SetupService(
            CreateDocument(
                "SER-001",
                "Service History",
                DocumentSource.Service));
    }

    private void VerifyNoDependencyCalls()
    {
        _salesApiMock.Verify(
            client => client.GetDocumentsAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _serviceApiMock.Verify(
            client => client.GetDocumentsAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // Test 01: Both systems succeed.

    [Fact]
    public async Task SearchAsync_WhenBothSourcesSucceed_ReturnsAllDocuments()
    {
        SetupSales(
            CreateDocument("SAL-001", "Invoice",
                DocumentSource.Sales),
            CreateDocument("SAL-002", "Agreement",
                DocumentSource.Sales),
            CreateDocument("SAL-003", "Receipt",
                DocumentSource.Sales));

        SetupService(
            CreateDocument("SER-001", "History",
                DocumentSource.Service),
            CreateDocument("SER-002", "Repair",
                DocumentSource.Service),
            CreateDocument("SER-003", "Maintenance",
                DocumentSource.Service));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(SearchStatus.Success, result.Status);
        Assert.Equal(6, result.TotalDocuments);
        Assert.Empty(result.FailedSources);
        Assert.False(result.IsPartialResult);

        _salesApiMock.Verify(
            client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()),
            Times.Once);

        _serviceApiMock.Verify(
            client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Test 02: Sales source fails.

    [Fact]
    public async Task SearchAsync_WhenSalesFails_ReturnsServiceDocuments()
    {
        SetupSalesFailure(
            new HttpRequestException("Sales unavailable"));

        SetupService(
            CreateDocument("SER-001", "History",
                DocumentSource.Service));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(
            SearchStatus.PartialSuccess,
            result.Status);

        Assert.True(result.IsPartialResult);

        Assert.Equal(
            DocumentSource.Sales,
            Assert.Single(result.FailedSources));

        Assert.Equal(
            DocumentSource.Service,
            Assert.Single(result.Documents).Source);
    }

    // Test 03: Service source fails.

    [Fact]
    public async Task SearchAsync_WhenServiceFails_ReturnsSalesDocuments()
    {
        SetupSales(
            CreateDocument("SAL-001", "Invoice",
                DocumentSource.Sales));

        SetupServiceFailure(
            new HttpRequestException("Service unavailable"));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(
            SearchStatus.PartialSuccess,
            result.Status);

        Assert.True(result.IsPartialResult);

        Assert.Equal(
            DocumentSource.Service,
            Assert.Single(result.FailedSources));

        Assert.Equal(
            DocumentSource.Sales,
            Assert.Single(result.Documents).Source);
    }

    // Test 04: Both sources fail.

    [Fact]
    public async Task SearchAsync_WhenBothSourcesFail_ReturnsFailed()
    {
        SetupSalesFailure(
            new HttpRequestException("Sales unavailable"));

        SetupServiceFailure(
            new HttpRequestException("Service unavailable"));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(SearchStatus.Failed, result.Status);
        Assert.Empty(result.Documents);
        Assert.Equal(0, result.TotalDocuments);
        Assert.False(result.IsPartialResult);
        Assert.Equal(2, result.FailedSources.Count);

        Assert.Contains(
            DocumentSource.Sales,
            result.FailedSources);

        Assert.Contains(
            DocumentSource.Service,
            result.FailedSources);
    }

    // Test 05: Both sources return empty results.

    [Fact]
    public async Task SearchAsync_WhenBothSourcesAreEmpty_ReturnsSuccess()
    {
        SetupSales();

        SetupService();

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(SearchStatus.Success, result.Status);
        Assert.Empty(result.Documents);
        Assert.Empty(result.FailedSources);
        Assert.Equal(0, result.TotalDocuments);
    }

    // Test 06: One source returns an empty collection.

    [Fact]
    public async Task SearchAsync_WhenOneSourceIsEmpty_ReturnsSuccess()
    {
        SetupSales();

        SetupService(
            CreateDocument("SER-001", "History",
                DocumentSource.Service));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(SearchStatus.Success, result.Status);
        Assert.Single(result.Documents);
        Assert.Empty(result.FailedSources);
        Assert.False(result.IsPartialResult);
    }

    // Test 07: Newest-first sorting.

    [Fact]
    public async Task SearchAsync_SortsDocumentsNewestFirst()
    {
        SetupSales(
            CreateDocument("SAL-001", "Invoice",
                DocumentSource.Sales, 1),
            CreateDocument("SAL-002", "Agreement",
                DocumentSource.Sales, 8));

        SetupService(
            CreateDocument("SER-001", "History",
                DocumentSource.Service, 5),
            CreateDocument("SER-002", "Repair",
                DocumentSource.Service, 12));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(
            new[]
            {
                "SER-002",
                "SAL-002",
                "SER-001",
                "SAL-001"
            },
            result.Documents.Select(document => document.Id));
    }

    // Test 08: Deterministic secondary sorting.

    [Fact]
    public async Task SearchAsync_WhenDatesMatch_SortsBySourceAndId()
    {
        SetupSales(
            CreateDocument("SAL-002", "Agreement",
                DocumentSource.Sales),
            CreateDocument("SAL-001", "Invoice",
                DocumentSource.Sales));

        SetupService(
            CreateDocument("SER-002", "Repair",
                DocumentSource.Service),
            CreateDocument("SER-001", "History",
                DocumentSource.Service));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(
            new[]
            {
                "SAL-001",
                "SAL-002",
                "SER-001",
                "SER-002"
            },
            result.Documents.Select(document => document.Id));
    }

    // Test 09: Duplicate IDs across external systems.

    [Fact]
    public async Task SearchAsync_WhenIdsMatchAcrossSources_RetainsBothDocuments()
    {
        SetupSales(
            CreateDocument("DOC-001", "Invoice",
                DocumentSource.Sales));

        SetupService(
            CreateDocument("DOC-001", "History",
                DocumentSource.Service));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(2, result.TotalDocuments);

        Assert.All(result.Documents, document =>
            Assert.Equal("DOC-001", document.Id));

        Assert.Contains(result.Documents,
            document => document.Source ==
                DocumentSource.Sales);

        Assert.Contains(result.Documents,
            document => document.Source ==
                DocumentSource.Service);
    }

    // Test 10: Correct source assignment.

    [Fact]
    public async Task SearchAsync_AssignsSourceFromActualExternalOperation()
    {
        SetupSales(
            CreateDocument("SAL-001", "Invoice",
                DocumentSource.Service));

        SetupService(
            CreateDocument("SER-001", "History",
                DocumentSource.Sales));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(
            DocumentSource.Sales,
            result.Documents.Single(document =>
                document.Id == "SAL-001").Source);

        Assert.Equal(
            DocumentSource.Service,
            result.Documents.Single(document =>
                document.Id == "SER-001").Source);
    }

    // Test 11: Invalid VIN.

    [Fact]
    public async Task SearchAsync_WhenVinIsInvalid_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _sut.SearchAsync(
                CreateRequest("ABC123"),
                CancellationToken.None));

        VerifyNoDependencyCalls();
    }

    // Test 12: Null request.

    [Fact]
    public async Task SearchAsync_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _sut.SearchAsync(
                null!,
                CancellationToken.None));

        VerifyNoDependencyCalls();
    }

    // Test 13: VIN normalization.

    [Fact]
    public async Task SearchAsync_NormalizesVinBeforeCallingDependencies()
    {
        SetupSuccessfulApis();

        var result = await _sut.SearchAsync(
            CreateRequest("  1hgcm82633a004352  "),
            CancellationToken.None);

        Assert.Equal(ValidVin, result.Vin);
        Assert.Equal(2, result.TotalDocuments);

        _salesApiMock.Verify(
            client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()),
            Times.Once);

        _serviceApiMock.Verify(
            client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Test 14: Successful search history.

    [Fact]
    public async Task SearchAsync_WhenSuccessful_PersistsCorrectHistory()
    {
        SetupSuccessfulApis();

        var before = DateTimeOffset.UtcNow;

        await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        var after = DateTimeOffset.UtcNow;

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.Is<SearchHistory>(history =>
                    history.Id != Guid.Empty &&
                    history.Vin == ValidVin &&
                    history.Status == SearchStatus.Success &&
                    history.TotalDocuments == 2 &&
                    history.SalesSucceeded &&
                    history.ServiceSucceeded &&
                    history.SearchedAt >= before &&
                    history.SearchedAt <= after &&
                    history.DurationMs >= 0),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Test 15: Partial search history.

    [Fact]
    public async Task SearchAsync_WhenPartial_PersistsFailureFlags()
    {
        SetupSalesFailure(
            new HttpRequestException("Sales unavailable"));

        SetupService(
            CreateDocument("SER-001", "History",
                DocumentSource.Service));

        await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.Is<SearchHistory>(history =>
                    history.Vin == ValidVin &&
                    history.Status ==
                        SearchStatus.PartialSuccess &&
                    history.TotalDocuments == 1 &&
                    !history.SalesSucceeded &&
                    history.ServiceSucceeded),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Test 16: Failed search history.

    [Fact]
    public async Task SearchAsync_WhenFailed_PersistsFailedHistory()
    {
        SetupSalesFailure(
            new HttpRequestException("Sales unavailable"));

        SetupServiceFailure(
            new HttpRequestException("Service unavailable"));

        await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.Is<SearchHistory>(history =>
                    history.Vin == ValidVin &&
                    history.Status == SearchStatus.Failed &&
                    history.TotalDocuments == 0 &&
                    !history.SalesSucceeded &&
                    !history.ServiceSucceeded),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Test 17: Persistence failure tolerance.

    [Fact]
    public async Task SearchAsync_WhenPersistenceFails_PreservesDocuments()
    {
        SetupSuccessfulApis();

        _repositoryMock
            .Setup(repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new InvalidOperationException(
                    "Database unavailable"));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(SearchStatus.Success, result.Status);
        Assert.Equal(2, result.TotalDocuments);
    }

    // Test 18: External timeout.

    [Fact]
    public async Task SearchAsync_WhenExternalSourceTimesOut_ReturnsPartialSuccess()
    {
        SetupSalesFailure(
            new TimeoutException("Sales timeout"));

        SetupService(
            CreateDocument("SER-001", "History",
                DocumentSource.Service));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(
            SearchStatus.PartialSuccess,
            result.Status);

        Assert.Equal(
            DocumentSource.Sales,
            Assert.Single(result.FailedSources));

        Assert.Single(result.Documents);
    }

    // Test 19: External JSON failure.

    [Fact]
    public async Task SearchAsync_WhenExternalJsonIsInvalid_ReturnsPartialSuccess()
    {
        SetupSales(
            CreateDocument("SAL-001", "Invoice",
                DocumentSource.Sales));

        SetupServiceFailure(
            new JsonException("Invalid external JSON"));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(
            SearchStatus.PartialSuccess,
            result.Status);

        Assert.Equal(
            DocumentSource.Service,
            Assert.Single(result.FailedSources));

        Assert.Single(result.Documents);
    }

    // Test 20: Unexpected exceptions propagate.

    [Fact]
    public async Task SearchAsync_WhenUnexpectedExceptionOccurs_PropagatesException()
    {
        SetupSalesFailure(
            new InvalidOperationException(
                "Unexpected application error"));

        SetupService(
            CreateDocument("SER-001", "History",
                DocumentSource.Service));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _sut.SearchAsync(
                CreateRequest(),
                CancellationToken.None));

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}

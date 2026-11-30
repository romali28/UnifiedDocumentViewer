using System.Net.Http;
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
    private const string ValidVin = "1HGCM82633A004352";

    private readonly Mock<ISalesApiClient> _salesApiMock;
    private readonly Mock<IServiceApiClient> _serviceApiMock;
    private readonly Mock<ISearchHistoryRepository> _repositoryMock;

    private readonly DocumentAggregationService _sut;

    public DocumentAggregationServiceTests()
    {
        _salesApiMock = new Mock<ISalesApiClient>();

        _serviceApiMock = new Mock<IServiceApiClient>();

        _repositoryMock = new Mock<ISearchHistoryRepository>();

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

    // Helper: Create a synthetic vehicle document.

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

    // Helper: Create a valid search request.

    private static DocumentSearchRequest CreateRequest(
        string vin = ValidVin)
    {
        return new DocumentSearchRequest
        {
            Vin = vin
        };
    }

    // Helper: Configure successful Sales response.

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

    // Helper: Configure successful Service response.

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

    // Helper: Configure Sales API failure.

    private void SetupSalesFailure(Exception exception)
    {
        _salesApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);
    }

    // Helper: Configure Service API failure.

    private void SetupServiceFailure(Exception exception)
    {
        _serviceApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);
    }

    // Test 01: Both APIs succeed.

    [Fact]
    public async Task SearchAsync_WhenBothApisSucceed_ReturnsAllDocuments()
    {
        // Arrange

        SetupSales(
            CreateDocument(
                "SAL-001", "Purchase Invoice",
                DocumentSource.Sales),

            CreateDocument(
                "SAL-002", "Sales Agreement",
                DocumentSource.Sales),

            CreateDocument(
                "SAL-003", "Delivery Receipt",
                DocumentSource.Sales));

        SetupService(
            CreateDocument(
                "SER-001", "Service History",
                DocumentSource.Service),

            CreateDocument(
                "SER-002", "Repair Invoice",
                DocumentSource.Service),

            CreateDocument(
                "SER-003", "Maintenance Report",
                DocumentSource.Service));

        // Act

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        // Assert

        Assert.Equal(SearchStatus.Success, result.Status);
        Assert.Equal(ValidVin, result.Vin);
        Assert.Equal(6, result.TotalDocuments);
        Assert.Equal(6, result.Documents.Count);
        Assert.False(result.IsPartialResult);
        Assert.Empty(result.FailedSources);

        Assert.Equal(
            3,
            result.Documents.Count(
                document =>
                    document.Source == DocumentSource.Sales));

        Assert.Equal(
            3,
            result.Documents.Count(
                document =>
                    document.Source == DocumentSource.Service));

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

    // Test 02: Sales API fails.

    [Fact]
    public async Task SearchAsync_WhenSalesFails_ReturnsPartialResult()
    {
        // Arrange

        SetupSalesFailure(
            new HttpRequestException("Sales unavailable"));

        SetupService(
            CreateDocument(
                "SER-001", "Service History",
                DocumentSource.Service));

        // Act

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        // Assert

        Assert.Equal(
            SearchStatus.PartialSuccess,
            result.Status);

        Assert.True(result.IsPartialResult);
        Assert.Equal(1, result.TotalDocuments);

        Assert.Equal(
            DocumentSource.Sales,
            Assert.Single(result.FailedSources));

        Assert.Equal(
            DocumentSource.Service,
            Assert.Single(result.Documents).Source);
    }

    // Test 03: Service API fails.

    [Fact]
    public async Task SearchAsync_WhenServiceFails_ReturnsPartialResult()
    {
        SetupSales(
            CreateDocument(
                "SAL-001", "Purchase Invoice",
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
        Assert.Equal(1, result.TotalDocuments);

        Assert.Equal(
            DocumentSource.Service,
            Assert.Single(result.FailedSources));

        Assert.Equal(
            DocumentSource.Sales,
            Assert.Single(result.Documents).Source);
    }

    // Test 04: Both APIs fail.

    [Fact]
    public async Task SearchAsync_WhenBothApisFail_ReturnsFailedResult()
    {
        SetupSalesFailure(
            new HttpRequestException("Sales unavailable"));

        SetupServiceFailure(
            new HttpRequestException("Service unavailable"));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(SearchStatus.Failed, result.Status);

        Assert.Equal(0, result.TotalDocuments);
        Assert.Empty(result.Documents);
        Assert.False(result.IsPartialResult);

        Assert.Equal(2, result.FailedSources.Count);

        Assert.Contains(
            DocumentSource.Sales,
            result.FailedSources);

        Assert.Contains(
            DocumentSource.Service,
            result.FailedSources);
    }

    // Test 05: Both APIs return empty collections.

    [Fact]
    public async Task SearchAsync_WhenBothApisReturnEmpty_ReturnsSuccess()
    {
        SetupSales();
        SetupService();

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(SearchStatus.Success, result.Status);
        Assert.Equal(0, result.TotalDocuments);
        Assert.Empty(result.Documents);
        Assert.Empty(result.FailedSources);
        Assert.False(result.IsPartialResult);
    }

    // Test 06: One API returns an empty collection.

    [Fact]
    public async Task SearchAsync_WhenOneApiReturnsEmpty_ReturnsSuccess()
    {
        SetupSales();

        SetupService(
            CreateDocument(
                "SER-001", "Service History",
                DocumentSource.Service));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(SearchStatus.Success, result.Status);
        Assert.Equal(1, result.TotalDocuments);
        Assert.Empty(result.FailedSources);
        Assert.False(result.IsPartialResult);
    }

    // Test 07: Documents are sorted newest first.

    [Fact]
    public async Task SearchAsync_WhenDocumentsAreUnordered_SortsNewestFirst()
    {
        SetupSales(
            CreateDocument(
                "SAL-001", "Old Invoice",
                DocumentSource.Sales, 1, 1),

            CreateDocument(
                "SAL-002", "New Invoice",
                DocumentSource.Sales, 8, 1));

        SetupService(
            CreateDocument(
                "SER-001", "Latest Service",
                DocumentSource.Service, 12, 1),

            CreateDocument(
                "SER-002", "Previous Service",
                DocumentSource.Service, 6, 1));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        var expectedIds = new[]
        {
            "SER-001",
            "SAL-002",
            "SER-002",
            "SAL-001"
        };

        Assert.Equal(
            expectedIds,
            result.Documents.Select(document => document.Id));
    }

    // Test 08: Secondary sorting is deterministic.

    [Fact]
    public async Task SearchAsync_WhenDatesAreEqual_SortsBySourceAndId()
    {
        SetupSales(
            CreateDocument(
                "SAL-002", "Sales Agreement",
                DocumentSource.Sales),

            CreateDocument(
                "SAL-001", "Purchase Invoice",
                DocumentSource.Sales));

        SetupService(
            CreateDocument(
                "SER-002", "Repair Invoice",
                DocumentSource.Service),

            CreateDocument(
                "SER-001", "Service History",
                DocumentSource.Service));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        var expectedIds = new[]
        {
            "SAL-001",
            "SAL-002",
            "SER-001",
            "SER-002"
        };

        Assert.Equal(
            expectedIds,
            result.Documents.Select(document => document.Id));
    }

    // Test 09: Duplicate IDs from different sources.

    [Fact]
    public async Task SearchAsync_WhenIdsMatchAcrossSources_PreservesBothDocuments()
    {
        SetupSales(
            CreateDocument(
                "DOC-001", "Sales Document",
                DocumentSource.Sales));

        SetupService(
            CreateDocument(
                "DOC-001", "Service Document",
                DocumentSource.Service));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(2, result.TotalDocuments);

        Assert.All(
            result.Documents,
            document => Assert.Equal("DOC-001", document.Id));

        Assert.Contains(
            result.Documents,
            document =>
                document.Source == DocumentSource.Sales);

        Assert.Contains(
            result.Documents,
            document =>
                document.Source == DocumentSource.Service);
    }

    // Test 10: Source information is assigned correctly.

    [Fact]
    public async Task SearchAsync_WhenSourceMetadataIsIncorrect_AssignsCorrectSource()
    {
        SetupSales(
            CreateDocument(
                "SAL-001", "Purchase Invoice",
                DocumentSource.Service));

        SetupService(
            CreateDocument(
                "SER-001", "Service History",
                DocumentSource.Sales));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        var salesDocument = result.Documents.Single(
            document => document.Id == "SAL-001");

        var serviceDocument = result.Documents.Single(
            document => document.Id == "SER-001");

        Assert.Equal(
            DocumentSource.Sales,
            salesDocument.Source);

        Assert.Equal(
            DocumentSource.Service,
            serviceDocument.Source);
    }

    // Test 11: Invalid VIN must not call dependencies.

    [Fact]
    public async Task SearchAsync_WhenVinIsInvalid_ThrowsArgumentException()
    {
        var request = CreateRequest("ABC123");

        await Assert.ThrowsAsync<ArgumentException>(
            () => _sut.SearchAsync(
                request,
                CancellationToken.None));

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

    // Test 12: Null search request.

    [Fact]
    public async Task SearchAsync_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _sut.SearchAsync(
                null!,
                CancellationToken.None));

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

    // Test 13: VIN normalization before API calls.

    [Fact]
    public async Task SearchAsync_WhenVinIsLowercase_NormalizesBeforeFetching()
    {
        SetupSales();
        SetupService();

        var request = CreateRequest(
            "  1hgcm82633a004352  ");

        var result = await _sut.SearchAsync(
            request,
            CancellationToken.None);

        Assert.Equal(ValidVin, result.Vin);
        Assert.Equal(SearchStatus.Success, result.Status);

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
    public async Task SearchAsync_WhenSuccessful_PersistsCorrectSearchHistory()
    {
        SetupSales(
            CreateDocument(
                "SAL-001", "Purchase Invoice",
                DocumentSource.Sales));

        SetupService(
            CreateDocument(
                "SER-001", "Service History",
                DocumentSource.Service));

        var beforeSearch = DateTimeOffset.UtcNow;

        await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        var afterSearch = DateTimeOffset.UtcNow;

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.Is<SearchHistory>(history =>
                    history.Id != Guid.Empty &&
                    history.Vin == ValidVin &&
                    history.TotalDocuments == 2 &&
                    history.Status == SearchStatus.Success &&
                    history.SalesSucceeded &&
                    history.ServiceSucceeded &&
                    history.DurationMs >= 0 &&
                    history.SearchedAt >= beforeSearch &&
                    history.SearchedAt <= afterSearch),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Test 15: Partial search history.

    [Fact]
    public async Task SearchAsync_WhenPartiallySuccessful_PersistsFailureFlags()
    {
        SetupSalesFailure(
            new HttpRequestException("Sales unavailable"));

        SetupService(
            CreateDocument(
                "SER-001", "Service History",
                DocumentSource.Service));

        await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.Is<SearchHistory>(history =>
                    history.Vin == ValidVin &&
                    history.TotalDocuments == 1 &&
                    history.Status ==
                        SearchStatus.PartialSuccess &&
                    !history.SalesSucceeded &&
                    history.ServiceSucceeded),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Test 16: Failed search history.

    [Fact]
    public async Task SearchAsync_WhenBothApisFail_PersistsFailedSearchHistory()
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
                    history.TotalDocuments == 0 &&
                    history.Status == SearchStatus.Failed &&
                    !history.SalesSucceeded &&
                    !history.ServiceSucceeded),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Test 17: Database failure must not discard documents.

    [Fact]
    public async Task SearchAsync_WhenPersistenceFails_PreservesRetrievedDocuments()
    {
        SetupSales(
            CreateDocument(
                "SAL-001", "Purchase Invoice",
                DocumentSource.Sales));

        SetupService(
            CreateDocument(
                "SER-001", "Service History",
                DocumentSource.Service));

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
        Assert.Equal(2, result.Documents.Count);
        Assert.Empty(result.FailedSources);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Test 18: External timeout.

    [Fact]
    public async Task SearchAsync_WhenSalesTimesOut_ReturnsPartialResult()
    {
        SetupSalesFailure(
            new TimeoutException("Sales request timed out"));

        SetupService(
            CreateDocument(
                "SER-001", "Service History",
                DocumentSource.Service));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(
            SearchStatus.PartialSuccess,
            result.Status);

        Assert.True(result.IsPartialResult);
        Assert.Equal(1, result.TotalDocuments);

        Assert.Equal(
            DocumentSource.Sales,
            Assert.Single(result.FailedSources));
    }

    // Test 19: Malformed external JSON.

    [Fact]
    public async Task SearchAsync_WhenServiceReturnsInvalidJson_ReturnsPartialResult()
    {
        SetupSales(
            CreateDocument(
                "SAL-001", "Purchase Invoice",
                DocumentSource.Sales));

        SetupServiceFailure(
            new JsonException("Invalid JSON response"));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        Assert.Equal(
            SearchStatus.PartialSuccess,
            result.Status);

        Assert.Equal(1, result.TotalDocuments);

        Assert.Equal(
            DocumentSource.Service,
            Assert.Single(result.FailedSources));
    }

    // Test 20: Unexpected programming errors must propagate.

    [Fact]
    public async Task SearchAsync_WhenUnexpectedErrorOccurs_PropagatesException()
    {
        SetupSalesFailure(
            new InvalidOperationException(
                "Unexpected application error"));

        SetupService();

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

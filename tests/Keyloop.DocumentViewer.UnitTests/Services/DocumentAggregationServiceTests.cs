using Keyloop.DocumentViewer.Application.DTOs;
using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Application.Services;
using Keyloop.DocumentViewer.Domain.Entities;
using Keyloop.DocumentViewer.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Keyloop.DocumentViewer.UnitTests.Services;

public class DocumentAggregationConcurrencyTests
{
    private const string ValidVin = "1HGCM82633A004352";

    private static readonly TimeSpan TestTimeout =
        TimeSpan.FromSeconds(5);

    private readonly Mock<ISalesApiClient> _salesApiMock;

    private readonly Mock<IServiceApiClient> _serviceApiMock;

    private readonly Mock<ISearchHistoryRepository>
        _repositoryMock;

    private readonly DocumentAggregationService _sut;

    public DocumentAggregationConcurrencyTests()
    {
        _salesApiMock = new Mock<ISalesApiClient>();

        _serviceApiMock = new Mock<IServiceApiClient>();

        _repositoryMock =
            new Mock<ISearchHistoryRepository>();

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

    // Helper: Create a valid search request.

    private static DocumentSearchRequest CreateRequest()
    {
        return new DocumentSearchRequest
        {
            Vin = ValidVin
        };
    }

    // Helper: Create a synthetic document.

    private static VehicleDocument CreateDocument(
        string id,
        DocumentSource source)
    {
        return new VehicleDocument
        {
            Id = id,
            Vin = ValidVin,
            Name = $"{source} Document",
            Source = source,
            CreatedAt = new DateTimeOffset(
                2025, 1, 1,
                0, 0, 0,
                TimeSpan.Zero)
        };
    }

    // Helper: Create an independently controlled task.

    private static TaskCompletionSource<T>
        CreateCompletionSource<T>()
    {
        return new TaskCompletionSource<T>(
            TaskCreationOptions
                .RunContinuationsAsynchronously);
    }

    // Helper: Create a successful document response.

    private static IReadOnlyList<VehicleDocument>
        CreateDocuments(
            string id,
            DocumentSource source)
    {
        return new[]
        {
            CreateDocument(id, source)
        };
    }

    // Helper: Configure immediate successful responses.

    private void SetupSuccessfulApis()
    {
        _salesApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                CreateDocuments(
                    "SAL-001",
                    DocumentSource.Sales));

        _serviceApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                CreateDocuments(
                    "SER-001",
                    DocumentSource.Service));
    }

    // Helper: Configure controlled asynchronous operations.
    // Each operation signals when it starts and waits
    // until its completion source is released.

    private void SetupControlledApis(
        TaskCompletionSource<bool> salesStarted,
        TaskCompletionSource<bool> serviceStarted,
        TaskCompletionSource<IReadOnlyList<VehicleDocument>>
            salesCompletion,
        TaskCompletionSource<IReadOnlyList<VehicleDocument>>
            serviceCompletion)
    {
        _salesApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .Returns(
                (string vin, CancellationToken token) =>
                {
                    salesStarted.TrySetResult(true);

                    return salesCompletion.Task.WaitAsync(
                        token);
                });

        _serviceApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .Returns(
                (string vin, CancellationToken token) =>
                {
                    serviceStarted.TrySetResult(true);

                    return serviceCompletion.Task.WaitAsync(
                        token);
                });
    }

    // Test 01: Prove concurrent external API execution.

    [Fact]
    public async Task SearchAsync_StartsBothExternalApisConcurrently()
    {
        // Arrange

        var salesStarted =
            CreateCompletionSource<bool>();

        var serviceStarted =
            CreateCompletionSource<bool>();

        var salesCompletion =
            CreateCompletionSource<
                IReadOnlyList<VehicleDocument>>();

        var serviceCompletion =
            CreateCompletionSource<
                IReadOnlyList<VehicleDocument>>();

        SetupControlledApis(
            salesStarted,
            serviceStarted,
            salesCompletion,
            serviceCompletion);

        // Act

        var searchTask = _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        try
        {
            // Both operations must start before either
            // operation is allowed to complete.

            await Task.WhenAll(
                    salesStarted.Task,
                    serviceStarted.Task)
                .WaitAsync(TestTimeout);

            // Assert

            Assert.True(salesStarted.Task.IsCompletedSuccessfully);

            Assert.True(serviceStarted.Task.IsCompletedSuccessfully);

            Assert.False(salesCompletion.Task.IsCompleted);

            Assert.False(serviceCompletion.Task.IsCompleted);

            Assert.False(searchTask.IsCompleted);
        }
        finally
        {
            // Always release pending operations,
            // even if an assertion fails.

            salesCompletion.TrySetResult(
                CreateDocuments(
                    "SAL-001",
                    DocumentSource.Sales));

            serviceCompletion.TrySetResult(
                CreateDocuments(
                    "SER-001",
                    DocumentSource.Service));
        }

        var result = await searchTask.WaitAsync(
            TestTimeout);

        Assert.Equal(
            SearchStatus.Success,
            result.Status);

        Assert.Equal(2, result.TotalDocuments);
    }

    // Test 02: Sales completes before Service.

    [Fact]
    public async Task SearchAsync_WhenSalesCompletesFirst_WaitsForService()
    {
        var salesStarted =
            CreateCompletionSource<bool>();

        var serviceStarted =
            CreateCompletionSource<bool>();

        var salesCompletion =
            CreateCompletionSource<
                IReadOnlyList<VehicleDocument>>();

        var serviceCompletion =
            CreateCompletionSource<
                IReadOnlyList<VehicleDocument>>();

        SetupControlledApis(
            salesStarted,
            serviceStarted,
            salesCompletion,
            serviceCompletion);

        var searchTask = _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        try
        {
            await Task.WhenAll(
                    salesStarted.Task,
                    serviceStarted.Task)
                .WaitAsync(TestTimeout);

            salesCompletion.SetResult(
                CreateDocuments(
                    "SAL-001",
                    DocumentSource.Sales));

            Assert.True(
                salesCompletion.Task.IsCompletedSuccessfully);

            Assert.False(
                serviceCompletion.Task.IsCompleted);

            Assert.False(searchTask.IsCompleted);
        }
        finally
        {
            salesCompletion.TrySetResult(
                CreateDocuments(
                    "SAL-001",
                    DocumentSource.Sales));

            serviceCompletion.TrySetResult(
                CreateDocuments(
                    "SER-001",
                    DocumentSource.Service));
        }

        var result = await searchTask.WaitAsync(
            TestTimeout);

        Assert.Equal(
            SearchStatus.Success,
            result.Status);

        Assert.Equal(2, result.TotalDocuments);
    }

    // Test 03: Service completes before Sales.

    [Fact]
    public async Task SearchAsync_WhenServiceCompletesFirst_WaitsForSales()
    {
        var salesStarted =
            CreateCompletionSource<bool>();

        var serviceStarted =
            CreateCompletionSource<bool>();

        var salesCompletion =
            CreateCompletionSource<
                IReadOnlyList<VehicleDocument>>();

        var serviceCompletion =
            CreateCompletionSource<
                IReadOnlyList<VehicleDocument>>();

        SetupControlledApis(
            salesStarted,
            serviceStarted,
            salesCompletion,
            serviceCompletion);

        var searchTask = _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        try
        {
            await Task.WhenAll(
                    salesStarted.Task,
                    serviceStarted.Task)
                .WaitAsync(TestTimeout);

            serviceCompletion.SetResult(
                CreateDocuments(
                    "SER-001",
                    DocumentSource.Service));

            Assert.True(
                serviceCompletion.Task.IsCompletedSuccessfully);

            Assert.False(
                salesCompletion.Task.IsCompleted);

            Assert.False(searchTask.IsCompleted);
        }
        finally
        {
            salesCompletion.TrySetResult(
                CreateDocuments(
                    "SAL-001",
                    DocumentSource.Sales));

            serviceCompletion.TrySetResult(
                CreateDocuments(
                    "SER-001",
                    DocumentSource.Service));
        }

        var result = await searchTask.WaitAsync(
            TestTimeout);

        Assert.Equal(
            SearchStatus.Success,
            result.Status);

        Assert.Equal(2, result.TotalDocuments);
    }

    // Test 04: Request is cancelled before execution.

    [Fact]
    public async Task SearchAsync_WhenAlreadyCancelled_DoesNotCallDependencies()
    {
        // Arrange

        using var cancellationSource =
            new CancellationTokenSource();

        cancellationSource.Cancel();

        // Act and Assert

        await Assert.ThrowsAnyAsync<
            OperationCanceledException>(
            () => _sut.SearchAsync(
                CreateRequest(),
                cancellationSource.Token));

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

    // Test 05: Client cancellation during API retrieval.

    [Fact]
    public async Task SearchAsync_WhenCancelledDuringRetrieval_PropagatesCancellation()
    {
        using var cancellationSource =
            new CancellationTokenSource();

        var salesStarted =
            CreateCompletionSource<bool>();

        var serviceStarted =
            CreateCompletionSource<bool>();

        var salesCompletion =
            CreateCompletionSource<
                IReadOnlyList<VehicleDocument>>();

        var serviceCompletion =
            CreateCompletionSource<
                IReadOnlyList<VehicleDocument>>();

        SetupControlledApis(
            salesStarted,
            serviceStarted,
            salesCompletion,
            serviceCompletion);

        var searchTask = _sut.SearchAsync(
            CreateRequest(),
            cancellationSource.Token);

        try
        {
            await Task.WhenAll(
                    salesStarted.Task,
                    serviceStarted.Task)
                .WaitAsync(TestTimeout);

            cancellationSource.Cancel();

            await Assert.ThrowsAnyAsync<
                OperationCanceledException>(
                async () =>
                    await searchTask.WaitAsync(TestTimeout));

            Assert.True(searchTask.IsCanceled);

            _repositoryMock.Verify(
                repository => repository.AddAsync(
                    It.IsAny<SearchHistory>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }
        finally
        {
            cancellationSource.Cancel();

            salesCompletion.TrySetCanceled(
                cancellationSource.Token);

            serviceCompletion.TrySetCanceled(
                cancellationSource.Token);
        }
    }

    // Test 06: CancellationToken reaches both APIs.

    [Fact]
    public async Task SearchAsync_PassesCancellationTokenToBothApis()
    {
        SetupSuccessfulApis();

        using var cancellationSource =
            new CancellationTokenSource();

        var token = cancellationSource.Token;

        var result = await _sut.SearchAsync(
            CreateRequest(),
            token);

        Assert.Equal(
            SearchStatus.Success,
            result.Status);

        _salesApiMock.Verify(
            client => client.GetDocumentsAsync(
                ValidVin,
                token),
            Times.Once);

        _serviceApiMock.Verify(
            client => client.GetDocumentsAsync(
                ValidVin,
                token),
            Times.Once);
    }

    // Test 07: CancellationToken reaches the repository.

    [Fact]
    public async Task SearchAsync_PassesCancellationTokenToRepository()
    {
        SetupSuccessfulApis();

        using var cancellationSource =
            new CancellationTokenSource();

        var token = cancellationSource.Token;

        var result = await _sut.SearchAsync(
            CreateRequest(),
            token);

        Assert.Equal(
            SearchStatus.Success,
            result.Status);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                token),
            Times.Once);
    }

    // Test 08: External cancellation is not necessarily
    // client-request cancellation.

    [Fact]
    public async Task SearchAsync_WhenExternalOperationIsCancelled_ReturnsPartialResult()
    {
        using var cancellationSource =
            new CancellationTokenSource();

        _salesApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new OperationCanceledException(
                    "External operation cancelled"));

        _serviceApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                CreateDocuments(
                    "SER-001",
                    DocumentSource.Service));

        var result = await _sut.SearchAsync(
            CreateRequest(),
            cancellationSource.Token);

        Assert.False(
            cancellationSource.IsCancellationRequested);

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

    // Test 09: Cancellation during database persistence.

    [Fact]
    public async Task SearchAsync_WhenCancelledDuringPersistence_PropagatesCancellation()
    {
        SetupSuccessfulApis();

        using var cancellationSource =
            new CancellationTokenSource();

        var persistenceStarted =
            CreateCompletionSource<bool>();

        var persistenceCompletion =
            CreateCompletionSource<bool>();

        _repositoryMock
            .Setup(repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()))
            .Returns(
                (SearchHistory history,
                    CancellationToken token) =>
                {
                    persistenceStarted.TrySetResult(true);

                    return persistenceCompletion.Task
                        .WaitAsync(token);
                });

        var searchTask = _sut.SearchAsync(
            CreateRequest(),
            cancellationSource.Token);

        try
        {
            await persistenceStarted.Task.WaitAsync(
                TestTimeout);

            Assert.False(searchTask.IsCompleted);

            cancellationSource.Cancel();

            await Assert.ThrowsAnyAsync<
                OperationCanceledException>(
                async () =>
                    await searchTask.WaitAsync(TestTimeout));

            Assert.True(searchTask.IsCanceled);

            _repositoryMock.Verify(
                repository => repository.AddAsync(
                    It.IsAny<SearchHistory>(),
                    cancellationSource.Token),
                Times.Once);
        }
        finally
        {
            cancellationSource.Cancel();

            persistenceCompletion.TrySetCanceled(
                cancellationSource.Token);
        }
    }

    // Test 10: Database persistence must occur only after
    // both external operations have completed.

    [Fact]
    public async Task SearchAsync_DoesNotPersistBeforeBothApisComplete()
    {
        var salesStarted =
            CreateCompletionSource<bool>();

        var serviceStarted =
            CreateCompletionSource<bool>();

        var salesCompletion =
            CreateCompletionSource<
                IReadOnlyList<VehicleDocument>>();

        var serviceCompletion =
            CreateCompletionSource<
                IReadOnlyList<VehicleDocument>>();

        SetupControlledApis(
            salesStarted,
            serviceStarted,
            salesCompletion,
            serviceCompletion);

        bool? bothCompletedAtPersistence = null;

        _repositoryMock
            .Setup(repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()))
            .Callback<SearchHistory, CancellationToken>(
                (history, token) =>
                {
                    bothCompletedAtPersistence =
                        salesCompletion.Task.IsCompletedSuccessfully
                        &&
                        serviceCompletion.Task.IsCompletedSuccessfully;
                })
            .Returns(Task.CompletedTask);

        var searchTask = _sut.SearchAsync(
            CreateRequest(),
            CancellationToken.None);

        try
        {
            await Task.WhenAll(
                    salesStarted.Task,
                    serviceStarted.Task)
                .WaitAsync(TestTimeout);

            _repositoryMock.Verify(
                repository => repository.AddAsync(
                    It.IsAny<SearchHistory>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);

            Assert.False(searchTask.IsCompleted);

            salesCompletion.SetResult(
                CreateDocuments(
                    "SAL-001",
                    DocumentSource.Sales));

            _repositoryMock.Verify(
                repository => repository.AddAsync(
                    It.IsAny<SearchHistory>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);

            Assert.False(searchTask.IsCompleted);
        }
        finally
        {
            salesCompletion.TrySetResult(
                CreateDocuments(
                    "SAL-001",
                    DocumentSource.Sales));

            serviceCompletion.TrySetResult(
                CreateDocuments(
                    "SER-001",
                    DocumentSource.Service));
        }

        var result = await searchTask.WaitAsync(
            TestTimeout);

        Assert.Equal(
            SearchStatus.Success,
            result.Status);

        Assert.Equal(2, result.TotalDocuments);

        Assert.Equal<bool?>(
            true,
            bothCompletedAtPersistence);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.Is<SearchHistory>(history =>
                    history.TotalDocuments == 2 &&
                    history.SalesSucceeded &&
                    history.ServiceSucceeded),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

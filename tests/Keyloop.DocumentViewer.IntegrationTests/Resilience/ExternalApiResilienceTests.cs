using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Keyloop.DocumentViewer.Domain.Enums;
using Keyloop.DocumentViewer.IntegrationTests.Helpers;
using Xunit;

namespace Keyloop.DocumentViewer.IntegrationTests.Resilience;

public class ExternalApiResilienceTests
{
    private const string ValidVin =
        "1HGCM82633A004352";

    private const string OtherVin =
        "1HGCM82633A004353";

    private static readonly TimeSpan TestSafetyTimeout =
        TimeSpan.FromSeconds(15);

    // Helper: Create a valid external JSON response.

    private static HttpResponseMessage CreateSuccessfulResponse(
        string vin = ValidVin,
        string id = "DOC-001")
    {
        string json = JsonSerializer.Serialize(
            new[]
            {
                new
                {
                    id,
                    vin,
                    name = "Vehicle Document",

                    createdAt = new DateTimeOffset(
                        2025, 11, 15,
                        0, 0, 0,
                        TimeSpan.Zero)
                }
            });

        return new HttpResponseMessage(
            HttpStatusCode.OK)
        {
            Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json")
        };
    }

    // Helper: Create a successful empty response.

    private static HttpResponseMessage CreateEmptyResponse()
    {
        return new HttpResponseMessage(
            HttpStatusCode.OK)
        {
            Content = new StringContent(
                "[]",
                Encoding.UTF8,
                "application/json")
        };
    }

    // Helper: Create an HTTP failure response.

    private static HttpResponseMessage CreateErrorResponse(
        HttpStatusCode statusCode)
    {
        return new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(
                "{}",
                Encoding.UTF8,
                "application/json")
        };
    }

    // Test 01: Successful Sales request.

    [Fact]
    public async Task SalesClient_WhenRequestSucceeds_DoesNotRetry()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                    Task.FromResult(
                        CreateSuccessfulResponse(
                            id: "SAL-001")));

        await using var host =
            ResilienceTestHost.Create(handler);

        var documents =
            await host.SalesClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None);

        var document = Assert.Single(documents);

        Assert.Equal(
            "SAL-001",
            document.Id);

        Assert.Equal(
            ValidVin,
            document.Vin);

        Assert.Equal(
            DocumentSource.Sales,
            document.Source);

        Assert.Equal(
            1,
            handler.AttemptCount);
    }

    // Test 02: Successful Service request.

    [Fact]
    public async Task ServiceClient_WhenRequestSucceeds_DoesNotRetry()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                    Task.FromResult(
                        CreateSuccessfulResponse(
                            id: "SER-001")));

        await using var host =
            ResilienceTestHost.Create(handler);

        var documents =
            await host.ServiceClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None);

        var document = Assert.Single(documents);

        Assert.Equal(
            "SER-001",
            document.Id);

        Assert.Equal(
            DocumentSource.Service,
            document.Source);

        Assert.Equal(
            1,
            handler.AttemptCount);
    }

    // Test 03: HTTP 503 followed by success.

    [Fact]
    public async Task SalesClient_When503Occurs_RetriesAndRecovers()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                {
                    HttpResponseMessage response =
                        attempt == 1
                            ? CreateErrorResponse(
                                HttpStatusCode.ServiceUnavailable)
                            : CreateSuccessfulResponse();

                    return Task.FromResult(response);
                });

        await using var host =
            ResilienceTestHost.Create(handler);

        var documents =
            await host.SalesClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None);

        Assert.Single(documents);

        Assert.Equal(
            2,
            handler.AttemptCount);
    }

    // Test 04: Service API retry recovery.

    [Fact]
    public async Task ServiceClient_WhenTransientFailureOccurs_RetriesAndRecovers()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                {
                    HttpResponseMessage response =
                        attempt == 1
                            ? CreateErrorResponse(
                                HttpStatusCode.BadGateway)
                            : CreateSuccessfulResponse(
                                id: "SER-001");

                    return Task.FromResult(response);
                });

        await using var host =
            ResilienceTestHost.Create(handler);

        var documents =
            await host.ServiceClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None);

        var document = Assert.Single(documents);

        Assert.Equal(
            DocumentSource.Service,
            document.Source);

        Assert.Equal(
            2,
            handler.AttemptCount);
    }

    // Test 05: Retry exhaustion.

    [Fact]
    public async Task SalesClient_WhenBothAttemptsFail_ThrowsHttpRequestException()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                    Task.FromResult(
                        CreateErrorResponse(
                            HttpStatusCode.ServiceUnavailable)));

        await using var host =
            ResilienceTestHost.Create(handler);

        var exception =
            await Assert.ThrowsAsync<HttpRequestException>(
                () => host.SalesClient.GetDocumentsAsync(
                    ValidVin,
                    CancellationToken.None));

        Assert.Equal<HttpStatusCode?>(
            HttpStatusCode.ServiceUnavailable,
            exception.StatusCode);

        Assert.Equal(
            2,
            handler.AttemptCount);
    }

    // Tests 06-08: Permanent HTTP errors.

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.NotFound)]
    public async Task SalesClient_WhenPermanentHttpFailureOccurs_DoesNotRetry(
        HttpStatusCode statusCode)
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                    Task.FromResult(
                        CreateErrorResponse(statusCode)));

        await using var host =
            ResilienceTestHost.Create(handler);

        var exception =
            await Assert.ThrowsAsync<HttpRequestException>(
                () => host.SalesClient.GetDocumentsAsync(
                    ValidVin,
                    CancellationToken.None));

        Assert.Equal<HttpStatusCode?>(
            statusCode,
            exception.StatusCode);

        Assert.Equal(
            1,
            handler.AttemptCount);
    }

    // Test 09: HTTP 429 with Retry-After.

    [Fact]
    public async Task SalesClient_WhenRateLimited_RetriesAndRecovers()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                {
                    if (attempt == 1)
                    {
                        var response =
                            CreateErrorResponse(
                                HttpStatusCode.TooManyRequests);

                        response.Headers.RetryAfter =
                            new RetryConditionHeaderValue(
                                TimeSpan.FromSeconds(1));

                        return Task.FromResult(response);
                    }

                    return Task.FromResult(
                        CreateSuccessfulResponse());
                });

        await using var host =
            ResilienceTestHost.Create(handler);

        var documents =
            await host.SalesClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None);

        Assert.Single(documents);

        Assert.Equal(
            2,
            handler.AttemptCount);
    }

    // Test 10: Network failure followed by recovery.

    [Fact]
    public async Task SalesClient_WhenNetworkExceptionOccurs_RetriesAndRecovers()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                {
                    if (attempt == 1)
                    {
                        return Task.FromException<
                            HttpResponseMessage>(
                            new HttpRequestException(
                                "Simulated network failure"));
                    }

                    return Task.FromResult(
                        CreateSuccessfulResponse());
                });

        await using var host =
            ResilienceTestHost.Create(handler);

        var documents =
            await host.SalesClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None);

        Assert.Single(documents);

        Assert.Equal(
            2,
            handler.AttemptCount);
    }

    // Test 11: Disable retries through configuration.

    [Fact]
    public async Task SalesClient_WhenRetriesAreDisabled_DoesNotRetry()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                    Task.FromResult(
                        CreateErrorResponse(
                            HttpStatusCode.ServiceUnavailable)));

        await using var host =
            ResilienceTestHost.Create(
                handler,
                maxRetryAttempts: 0);

        await Assert.ThrowsAsync<HttpRequestException>(
            () => host.SalesClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None));

        Assert.Equal(
            1,
            handler.AttemptCount);
    }

    // Test 12: First attempt times out,
    // second attempt succeeds.

    [Fact]
    public async Task SalesClient_WhenFirstAttemptTimesOut_RetriesAndRecovers()
    {
        int firstAttemptCancelled = 0;

        using var handler =
            new ControlledHttpMessageHandler(
                async (attempt, request, token) =>
                {
                    if (attempt == 1)
                    {
                        try
                        {
                            await Task.Delay(
                                Timeout.InfiniteTimeSpan,
                                token);
                        }
                        catch (OperationCanceledException)
                            when (token.IsCancellationRequested)
                        {
                            Interlocked.Exchange(
                                ref firstAttemptCancelled,
                                1);

                            throw;
                        }
                    }

                    return CreateSuccessfulResponse();
                });

        await using var host =
            ResilienceTestHost.Create(
                handler,
                attemptTimeoutSeconds: 1,
                totalTimeoutSeconds: 8);

        var documents =
            await host.SalesClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None)
            .WaitAsync(TestSafetyTimeout);

        Assert.Single(documents);

        Assert.Equal(
            1,
            Volatile.Read(
                ref firstAttemptCancelled));

        Assert.Equal(
            2,
            handler.AttemptCount);
    }

    // Test 13: Both attempts exceed their timeout.

    [Fact]
    public async Task SalesClient_WhenBothAttemptsTimeOut_ThrowsTimeoutException()
    {
        int cancelledAttempts = 0;

        using var handler =
            new ControlledHttpMessageHandler(
                async (attempt, request, token) =>
                {
                    try
                    {
                        await Task.Delay(
                            Timeout.InfiniteTimeSpan,
                            token);
                    }
                    catch (OperationCanceledException)
                        when (token.IsCancellationRequested)
                    {
                        Interlocked.Increment(
                            ref cancelledAttempts);

                        throw;
                    }

                    return CreateSuccessfulResponse();
                });

        await using var host =
            ResilienceTestHost.Create(
                handler,
                attemptTimeoutSeconds: 1,
                totalTimeoutSeconds: 8);

        var operation =
            host.SalesClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None);

        await Assert.ThrowsAsync<TimeoutException>(
            () => operation.WaitAsync(TestSafetyTimeout));

        // Ensure the exception came from the client,
        // not from the test's WaitAsync safety timeout.

        Assert.True(operation.IsFaulted);

        Assert.Equal(
            2,
            handler.AttemptCount);

        Assert.Equal(
            2,
            Volatile.Read(ref cancelledAttempts));
    }

    // Test 14: Total pipeline timeout.
    //
    // Retry-After exceeds the total timeout budget.
    // The outer timeout must stop the retry pipeline.

    [Fact]
    public async Task SalesClient_WhenTotalTimeoutExpires_StopsRetryPipeline()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                {
                    if (attempt == 1)
                    {
                        var response =
                            CreateErrorResponse(
                                HttpStatusCode.TooManyRequests);

                        response.Headers.RetryAfter =
                            new RetryConditionHeaderValue(
                                TimeSpan.FromSeconds(30));

                        return Task.FromResult(response);
                    }

                    return Task.FromResult(
                        CreateSuccessfulResponse());
                });

        await using var host =
            ResilienceTestHost.Create(
                handler,
                attemptTimeoutSeconds: 1,
                totalTimeoutSeconds: 2);

        var operation =
            host.SalesClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None);

        await Assert.ThrowsAsync<TimeoutException>(
            () => operation.WaitAsync(TestSafetyTimeout));

        Assert.True(operation.IsFaulted);

        // The total budget expires during retry delay.

        Assert.Equal(
            1,
            handler.AttemptCount);
    }

    // Test 15: Client cancellation before execution.

    [Fact]
    public async Task SalesClient_WhenAlreadyCancelled_DoesNotSendHttpRequest()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                    Task.FromResult(
                        CreateSuccessfulResponse()));

        await using var host =
            ResilienceTestHost.Create(handler);

        using var cancellationSource =
            new CancellationTokenSource();

        cancellationSource.Cancel();

        await Assert.ThrowsAnyAsync<
            OperationCanceledException>(
            () => host.SalesClient.GetDocumentsAsync(
                ValidVin,
                cancellationSource.Token));

        Assert.Equal(
            0,
            handler.AttemptCount);
    }

    // Test 16: Cancellation during an active HTTP attempt.

    [Fact]
    public async Task SalesClient_WhenCancelledDuringRequest_DoesNotRetry()
    {
        var requestStarted =
            new TaskCompletionSource<bool>(
                TaskCreationOptions
                    .RunContinuationsAsynchronously);

        int transportCancellationObserved = 0;

        using var handler =
            new ControlledHttpMessageHandler(
                async (attempt, request, token) =>
                {
                    requestStarted.TrySetResult(true);

                    try
                    {
                        await Task.Delay(
                            Timeout.InfiniteTimeSpan,
                            token);
                    }
                    catch (OperationCanceledException)
                        when (token.IsCancellationRequested)
                    {
                        Interlocked.Exchange(
                            ref transportCancellationObserved,
                            1);

                        throw;
                    }

                    return CreateSuccessfulResponse();
                });

        await using var host =
            ResilienceTestHost.Create(
                handler,
                attemptTimeoutSeconds: 10,
                totalTimeoutSeconds: 15);

        using var cancellationSource =
            new CancellationTokenSource();

        var operation =
            host.SalesClient.GetDocumentsAsync(
                ValidVin,
                cancellationSource.Token);

        try
        {
            await requestStarted.Task.WaitAsync(
                TestSafetyTimeout);

            cancellationSource.Cancel();

            await Assert.ThrowsAnyAsync<
                OperationCanceledException>(
                async () =>
                    await operation.WaitAsync(
                        TestSafetyTimeout));

            Assert.True(operation.IsCanceled);

            Assert.Equal(
                1,
                handler.AttemptCount);

            Assert.Equal(
                1,
                Volatile.Read(
                    ref transportCancellationObserved));
        }
        finally
        {
            cancellationSource.Cancel();
        }
    }

    // Test 17: Invalid JSON must not trigger HTTP retry.

    [Fact]
    public async Task SalesClient_WhenResponseContainsInvalidJson_DoesNotRetry()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                {
                    var response =
                        new HttpResponseMessage(
                            HttpStatusCode.OK)
                        {
                            Content = new StringContent(
                                "{ invalid-json",
                                Encoding.UTF8,
                                "application/json")
                        };

                    return Task.FromResult(response);
                });

        await using var host =
            ResilienceTestHost.Create(handler);

        await Assert.ThrowsAsync<JsonException>(
            () => host.SalesClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None));

        Assert.Equal(
            1,
            handler.AttemptCount);
    }

    // Test 18: External response contains another VIN.

    [Fact]
    public async Task SalesClient_WhenResponseVinDoesNotMatch_RejectsResponse()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                    Task.FromResult(
                        CreateSuccessfulResponse(
                            vin: OtherVin)));

        await using var host =
            ResilienceTestHost.Create(handler);

        await Assert.ThrowsAsync<JsonException>(
            () => host.SalesClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None));

        Assert.Equal(
            1,
            handler.AttemptCount);
    }

    // Test 19: Successful empty response.

    [Fact]
    public async Task SalesClient_WhenResponseIsEmpty_ReturnsEmptyCollection()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                    Task.FromResult(
                        CreateEmptyResponse()));

        await using var host =
            ResilienceTestHost.Create(handler);

        var documents =
            await host.SalesClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None);

        Assert.Empty(documents);

        Assert.Equal(
            1,
            handler.AttemptCount);
    }

    // Test 20: Verify endpoint and source mapping.

    [Fact]
    public async Task ServiceClient_UsesCorrectEndpointAndSource()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                (attempt, request, token) =>
                    Task.FromResult(
                        CreateSuccessfulResponse(
                            id: "SER-001")));

        await using var host =
            ResilienceTestHost.Create(handler);

        var documents =
            await host.ServiceClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None);

        var document = Assert.Single(documents);

        Assert.Equal(
            DocumentSource.Service,
            document.Source);

        Assert.Equal(
            "SER-001",
            document.Id);

        var requestUri =
            Assert.Single(handler.RequestedUris);

        Assert.Equal(
            $"/api/service/documents/{ValidVin}",
            requestUri.AbsolutePath);

        Assert.Equal(
            "?mode=success",
            requestUri.Query);

        Assert.Equal(
            "localhost",
            requestUri.Host);

        Assert.Equal(
            5101,
            requestUri.Port);

        Assert.Equal(
            1,
            handler.AttemptCount);
    }

    // Test 21: Service API timeout translation.

    [Fact]
    public async Task ServiceClient_WhenBothAttemptsTimeOut_ThrowsTimeoutException()
    {
        int cancelledAttempts = 0;

        using var handler =
            new ControlledHttpMessageHandler(
                async (attempt, request, token) =>
                {
                    try
                    {
                        await Task.Delay(
                            Timeout.InfiniteTimeSpan,
                            token);
                    }
                    catch (OperationCanceledException)
                        when (token.IsCancellationRequested)
                    {
                        Interlocked.Increment(
                            ref cancelledAttempts);

                        throw;
                    }

                    return CreateSuccessfulResponse();
                });

        await using var host =
            ResilienceTestHost.Create(
                handler,
                attemptTimeoutSeconds: 1,
                totalTimeoutSeconds: 8);

        var operation =
            host.ServiceClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None);

        await Assert.ThrowsAsync<TimeoutException>(
            () => operation.WaitAsync(TestSafetyTimeout));

        Assert.True(operation.IsFaulted);

        Assert.Equal(2, handler.AttemptCount);

        Assert.Equal(
            2,
            Volatile.Read(ref cancelledAttempts));
    }

    // Test 22: Service API recovers after attempt timeout.

    [Fact]
    public async Task ServiceClient_WhenFirstAttemptTimesOut_RetriesAndRecovers()
    {
        using var handler =
            new ControlledHttpMessageHandler(
                async (attempt, request, token) =>
                {
                    if (attempt == 1)
                    {
                        await Task.Delay(
                            Timeout.InfiniteTimeSpan,
                            token);
                    }

                    return CreateSuccessfulResponse(
                        id: "SER-001");
                });

        await using var host =
            ResilienceTestHost.Create(
                handler,
                attemptTimeoutSeconds: 1,
                totalTimeoutSeconds: 8);

        var documents =
            await host.ServiceClient.GetDocumentsAsync(
                ValidVin,
                CancellationToken.None)
            .WaitAsync(TestSafetyTimeout);

        var document = Assert.Single(documents);

        Assert.Equal(
            DocumentSource.Service,
            document.Source);

        Assert.Equal(2, handler.AttemptCount);
    }


}

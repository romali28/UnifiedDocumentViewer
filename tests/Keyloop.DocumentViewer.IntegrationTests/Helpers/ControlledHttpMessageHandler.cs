using System.Collections.Concurrent;

namespace Keyloop.DocumentViewer.IntegrationTests.Helpers;

public sealed class ControlledHttpMessageHandler
    : HttpMessageHandler
{
    private readonly Func<
        int,
        HttpRequestMessage,
        CancellationToken,
        Task<HttpResponseMessage>> _responseFactory;

    private readonly ConcurrentQueue<Uri> _requestedUris
        = new();

    private int _attemptCount;

    public ControlledHttpMessageHandler(
        Func<
            int,
            HttpRequestMessage,
            CancellationToken,
            Task<HttpResponseMessage>> responseFactory)
    {
        _responseFactory = responseFactory;
    }

    public int AttemptCount =>
        Volatile.Read(ref _attemptCount);

    public IReadOnlyList<Uri> RequestedUris =>
        _requestedUris.ToArray();

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        int attempt = Interlocked.Increment(
            ref _attemptCount);

        if (request.RequestUri is not null)
        {
            _requestedUris.Enqueue(
                request.RequestUri);
        }

        return _responseFactory(
            attempt,
            request,
            cancellationToken);
    }
}

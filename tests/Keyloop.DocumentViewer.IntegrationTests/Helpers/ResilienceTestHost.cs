using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;

namespace Keyloop.DocumentViewer.IntegrationTests.Helpers;

public sealed class ResilienceTestHost : IAsyncDisposable
{
    private readonly ServiceProvider _serviceProvider;

    private readonly string _temporaryDirectory;

    private ResilienceTestHost(
        ServiceProvider serviceProvider,
        string temporaryDirectory)
    {
        _serviceProvider = serviceProvider;

        _temporaryDirectory = temporaryDirectory;
    }

    public ISalesApiClient SalesClient =>
        _serviceProvider
            .GetRequiredService<ISalesApiClient>();

    public IServiceApiClient ServiceClient =>
        _serviceProvider
            .GetRequiredService<IServiceApiClient>();

    public static ResilienceTestHost Create(
        ControlledHttpMessageHandler handler,
        int attemptTimeoutSeconds = 1,
        int totalTimeoutSeconds = 8,
        int maxRetryAttempts = 1,
        int retryDelayMilliseconds = 100)
    {
        string temporaryDirectory = Path.Combine(
            Path.GetTempPath(),
            "Keyloop.ResilienceTests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(
            temporaryDirectory);

        try
        {
            var settings =
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DocumentViewer"] =
                        "Data Source=resilience-test.db"
                };

            foreach (string source in
                new[] { "Sales", "Service" })
            {
                string prefix =
                    $"ExternalApis:{source}";

                settings[$"{prefix}:BaseUrl"] =
                    "http://localhost:5101/";

                settings[$"{prefix}:TimeoutSeconds"] =
                    attemptTimeoutSeconds.ToString();

                settings[$"{prefix}:TotalTimeoutSeconds"] =
                    totalTimeoutSeconds.ToString();

                settings[$"{prefix}:MaxRetryAttempts"] =
                    maxRetryAttempts.ToString();

                settings[$"{prefix}:RetryDelayMilliseconds"] =
                    retryDelayMilliseconds.ToString();

                settings[$"{prefix}:Mode"] =
                    "success";
            }

            IConfiguration configuration =
                new ConfigurationBuilder()
                    .AddInMemoryCollection(settings)
                    .Build();

            var services = new ServiceCollection();

            services.AddLogging();

            services.AddSingleton<IConfiguration>(
                configuration);

            // Register the real production Infrastructure.

            services.AddInfrastructure(
                configuration,
                temporaryDirectory);

            // Replace only the primary HTTP transport.
            // Existing resilience handlers remain registered.

            services.PostConfigureAll<HttpClientFactoryOptions>(
                options =>
                {
                    options.HttpMessageHandlerBuilderActions
                        .Add(builder =>
                        {
                            builder.PrimaryHandler.Dispose();

                            builder.PrimaryHandler =
                                new TransportAdapter(handler);
                        });
                });

            var serviceProvider =
                services.BuildServiceProvider(
                    new ServiceProviderOptions
                    {
                        ValidateScopes = true,
                        ValidateOnBuild = true
                    });

            return new ResilienceTestHost(
                serviceProvider,
                temporaryDirectory);
        }
        catch
        {
            if (Directory.Exists(temporaryDirectory))
            {
                Directory.Delete(
                    temporaryDirectory,
                    recursive: true);
            }

            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            await _serviceProvider.DisposeAsync();
        }
        finally
        {
            if (Directory.Exists(_temporaryDirectory))
            {
                Directory.Delete(
                    _temporaryDirectory,
                    recursive: true);
            }
        }
    }

    // Each HttpClient pipeline gets its own adapter.
    // The externally owned controlled handler is shared
    // only within an individual test.

    private sealed class TransportAdapter
        : HttpMessageHandler
    {
        private readonly HttpMessageInvoker _invoker;

        public TransportAdapter(
            HttpMessageHandler handler)
        {
            _invoker = new HttpMessageInvoker(
                handler,
                disposeHandler: false);
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return _invoker.SendAsync(
                request,
                cancellationToken);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _invoker.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}

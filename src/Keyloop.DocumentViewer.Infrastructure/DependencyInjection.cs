using System.Net;
using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Infrastructure.Clients;
using Keyloop.DocumentViewer.Infrastructure.Configuration;
using Keyloop.DocumentViewer.Infrastructure.Persistence;
using Keyloop.DocumentViewer.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Timeout;

namespace Keyloop.DocumentViewer.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        var externalApiSettings = configuration
            .GetSection(ExternalApiSettings.SectionName)
            .Get<ExternalApiSettings>()
            ?? throw new InvalidOperationException(
                "External API configuration is missing.");

        if (!IsValidSettings(externalApiSettings.Sales) ||
            !IsValidSettings(externalApiSettings.Service))
        {
            throw new InvalidOperationException(
                "External API configuration is invalid.");
        }

        // Register strongly typed configuration.

        services.AddOptions<ExternalApiSettings>()
            .Bind(configuration.GetSection(
                ExternalApiSettings.SectionName))
            .Validate(settings =>
                IsValidSettings(settings.Sales) &&
                IsValidSettings(settings.Service),
                "External API configuration is invalid.")
            .ValidateOnStart();

        // Register Sales API client.

        var salesClient = services.AddHttpClient<
            ISalesApiClient, SalesApiClient>(
            (serviceProvider, httpClient) =>
            {
                var settings = serviceProvider
                    .GetRequiredService<
                        IOptions<ExternalApiSettings>>()
                    .Value.Sales;

                ConfigureHttpClient(httpClient, settings);
            })
            .RemoveAllLoggers();

        AddResilience(
            salesClient,
            "sales-resilience",
            externalApiSettings.Sales);

        // Register Service API client.

        var serviceClient = services.AddHttpClient<
            IServiceApiClient, ServiceApiClient>(
            (serviceProvider, httpClient) =>
            {
                var settings = serviceProvider
                    .GetRequiredService<
                        IOptions<ExternalApiSettings>>()
                    .Value.Service;

                ConfigureHttpClient(httpClient, settings);
            })
            .RemoveAllLoggers();

        AddResilience(
            serviceClient,
            "service-resilience",
            externalApiSettings.Service);

        // Configure SQLite.

        var connectionString =
            configuration.GetConnectionString(
                "DocumentViewer")
            ?? throw new InvalidOperationException(
                "DocumentViewer connection string is missing.");

        var connectionBuilder =
            new SqliteConnectionStringBuilder(
                connectionString);

        if (!Path.IsPathRooted(
                connectionBuilder.DataSource))
        {
            connectionBuilder.DataSource =
                Path.GetFullPath(
                    connectionBuilder.DataSource,
                    contentRootPath);
        }

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlite(
                connectionBuilder.ConnectionString);
        });

        // Register repository.

        services.AddScoped<
            ISearchHistoryRepository,
            SearchHistoryRepository>();

        return services;
    }

    private static void ConfigureHttpClient(
        HttpClient httpClient,
        ExternalApiOptions settings)
    {
        httpClient.BaseAddress = new Uri(
            settings.BaseUrl.TrimEnd('/') + "/");

        // Timeout is managed by the resilience pipeline.

        httpClient.Timeout =
            System.Threading.Timeout.InfiniteTimeSpan;
    }

    private static void AddResilience(
        IHttpClientBuilder clientBuilder,
        string pipelineName,
        ExternalApiOptions settings)
    {
        clientBuilder.AddResilienceHandler(
            pipelineName,
            pipeline =>
            {
                // Overall HTTP execution budget.

                pipeline.AddTimeout(
                    TimeSpan.FromSeconds(
                        settings.TotalTimeoutSeconds));

                // Retry eligible transient failures.

                if (settings.MaxRetryAttempts > 0)
                {
                    pipeline.AddRetry(
                        new HttpRetryStrategyOptions
                        {
                            MaxRetryAttempts =
                                settings.MaxRetryAttempts,

                            Delay = TimeSpan.FromMilliseconds(
                                settings.RetryDelayMilliseconds),

                            BackoffType =
                                DelayBackoffType.Exponential,

                            UseJitter = true,

                            ShouldRetryAfterHeader = true,

                            ShouldHandle = args =>
                            {
                                if (args.Context
                                    .CancellationToken
                                    .IsCancellationRequested)
                                {
                                    return ValueTask.FromResult(
                                        false);
                                }

                                var exception =
                                    args.Outcome.Exception;

                                var response =
                                    args.Outcome.Result;

                                bool shouldRetry =
                                    exception is HttpRequestException
                                    or TimeoutRejectedException
                                    ||
                                    (response is not null &&
                                     IsTransientStatusCode(
                                         response.StatusCode));

                                return ValueTask.FromResult(
                                    shouldRetry);
                            }
                        });
                }

                // Timeout for each individual attempt.

                pipeline.AddTimeout(
                    TimeSpan.FromSeconds(
                        settings.TimeoutSeconds));
            });
    }

    private static bool IsTransientStatusCode(
        HttpStatusCode statusCode)
    {
        return statusCode is
            HttpStatusCode.RequestTimeout
            or HttpStatusCode.TooManyRequests
            or HttpStatusCode.InternalServerError
            or HttpStatusCode.BadGateway
            or HttpStatusCode.ServiceUnavailable
            or HttpStatusCode.GatewayTimeout;
    }

    private static bool IsValidSettings(
        ExternalApiOptions settings)
    {
        return Uri.TryCreate(
                   settings.BaseUrl,
                   UriKind.Absolute,
                   out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp ||
                   uri.Scheme == Uri.UriSchemeHttps)
               && settings.TimeoutSeconds > 0
               && settings.TotalTimeoutSeconds >=
                   settings.TimeoutSeconds
               && settings.MaxRetryAttempts is >= 0 and <= 1
               && settings.RetryDelayMilliseconds > 0
               && settings.Mode is
                   "success" or "empty"
                   or "failure" or "timeout";
    }
}
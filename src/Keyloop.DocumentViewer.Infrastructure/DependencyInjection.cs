using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Infrastructure.Clients;
using Keyloop.DocumentViewer.Infrastructure.Configuration;
using Keyloop.DocumentViewer.Infrastructure.Persistence;
using Keyloop.DocumentViewer.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Keyloop.DocumentViewer.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        // External API configuration.

        services.AddOptions<ExternalApiSettings>()
            .Bind(configuration.GetSection(
                ExternalApiSettings.SectionName))
            .Validate(settings =>
                IsValidSettings(settings.Sales) &&
                IsValidSettings(settings.Service),
                "External API configuration is invalid.")
            .ValidateOnStart();

        // Sales API HTTP client.

        services.AddHttpClient<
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

        // Service API HTTP client.

        services.AddHttpClient<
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

        // Database configuration.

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

        // Repository registration.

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

        httpClient.Timeout = TimeSpan.FromSeconds(
            settings.TimeoutSeconds);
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
               && settings.Mode is
                   "success" or "empty"
                   or "failure" or "timeout";
    }
}
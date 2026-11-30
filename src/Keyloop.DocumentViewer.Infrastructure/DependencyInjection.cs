using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Infrastructure.Clients;
using Keyloop.DocumentViewer.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Keyloop.DocumentViewer.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<ExternalApiSettings>()
            .Bind(configuration.GetSection(
                ExternalApiSettings.SectionName))
            .Validate(settings =>
                IsValidSettings(settings.Sales) &&
                IsValidSettings(settings.Service),
                "External API configuration is invalid.")
            .ValidateOnStart();

        services.AddHttpClient<ISalesApiClient, SalesApiClient>(
            (serviceProvider, httpClient) =>
            {
                var settings = serviceProvider
                    .GetRequiredService<
                        IOptions<ExternalApiSettings>>()
                    .Value.Sales;

                ConfigureHttpClient(httpClient, settings);
            })
            .RemoveAllLoggers();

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
                   "success" or "empty" or "failure" or "timeout";
    }
}
using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Domain.Entities;
using Keyloop.DocumentViewer.Domain.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace Keyloop.DocumentViewer.IntegrationTests.Factories;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    public const string ValidVin = "1HGCM82633A004352";

    public const string UnknownVin = "1HGCM82633A004353";

    public Mock<ISalesApiClient> SalesApiMock { get; }
        = new();

    public Mock<IServiceApiClient> ServiceApiMock { get; }
        = new();

    public Mock<ISearchHistoryRepository> RepositoryMock
        { get; } = new();

    public CustomWebApplicationFactory()
    {
        ConfigureSuccessfulResponses();

        RepositoryMock
            .Setup(repository => repository.AddAsync(
                It.IsAny<SearchHistory>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
    }

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureTestServices(services =>
        {
            // Remove real external API clients.

            services.RemoveAll<ISalesApiClient>();

            services.RemoveAll<IServiceApiClient>();

            // Remove the real repository.

            services.RemoveAll<ISearchHistoryRepository>();

            // Register controlled mock dependencies.

            services.AddSingleton<ISalesApiClient>(
                SalesApiMock.Object);

            services.AddSingleton<IServiceApiClient>(
                ServiceApiMock.Object);

            services.AddSingleton<ISearchHistoryRepository>(
                RepositoryMock.Object);
        });
    }

    private void ConfigureSuccessfulResponses()
    {
        SalesApiMock
            .Setup(client => client.GetDocumentsAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                Array.Empty<VehicleDocument>());

        ServiceApiMock
            .Setup(client => client.GetDocumentsAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                Array.Empty<VehicleDocument>());

        SalesApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateSalesDocuments());

        ServiceApiMock
            .Setup(client => client.GetDocumentsAsync(
                ValidVin,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateServiceDocuments());
    }

    private static IReadOnlyList<VehicleDocument>
        CreateSalesDocuments()
    {
        return new[]
        {
            CreateDocument(
                "SAL-001",
                "Purchase Invoice",
                DocumentSource.Sales,
                1, 12),

            CreateDocument(
                "SAL-002",
                "Sales Agreement",
                DocumentSource.Sales,
                1, 13),

            CreateDocument(
                "SAL-003",
                "Delivery Receipt",
                DocumentSource.Sales,
                1, 15)
        };
    }

    private static IReadOnlyList<VehicleDocument>
        CreateServiceDocuments()
    {
        return new[]
        {
            CreateDocument(
                "SER-001",
                "Service History",
                DocumentSource.Service,
                6, 20),

            CreateDocument(
                "SER-002",
                "Repair Invoice",
                DocumentSource.Service,
                8, 10),

            CreateDocument(
                "SER-003",
                "Maintenance Report",
                DocumentSource.Service,
                11, 15)
        };
    }

    private static VehicleDocument CreateDocument(
        string id,
        string name,
        DocumentSource source,
        int month,
        int day)
    {
        return new VehicleDocument
        {
            Id = id,
            Vin = ValidVin,
            Name = name,
            Source = source,

            CreatedAt = new DateTimeOffset(
                2025,
                month,
                day,
                0,
                0,
                0,
                TimeSpan.Zero)
        };
    }
}

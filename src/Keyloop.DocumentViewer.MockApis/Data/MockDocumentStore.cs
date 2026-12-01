using Keyloop.DocumentViewer.MockApis.Models;

namespace Keyloop.DocumentViewer.MockApis.Data;

public static class MockDocumentStore
{
    public const string SampleVin = "1HGCM82633A004352";

    private static readonly ExternalDocument[] SalesDocuments =
    [
        new ExternalDocument
        {
            Id = "SAL-001",
            Vin = SampleVin,
            Name = "Purchase Invoice",
            CreatedAt = new DateTimeOffset(
                2025, 1, 12, 0, 0, 0, TimeSpan.Zero)
        },
        new ExternalDocument
        {
            Id = "SAL-002",
            Vin = SampleVin,
            Name = "Sales Agreement",
            CreatedAt = new DateTimeOffset(
                2025, 1, 13, 0, 0, 0, TimeSpan.Zero)
        },
        new ExternalDocument
        {
            Id = "SAL-003",
            Vin = SampleVin,
            Name = "Delivery Receipt",
            CreatedAt = new DateTimeOffset(
                2025, 1, 15, 0, 0, 0, TimeSpan.Zero)
        }
    ];

    private static readonly ExternalDocument[] ServiceDocuments =
    [
        new ExternalDocument
        {
            Id = "SER-001",
            Vin = SampleVin,
            Name = "Service History",
            CreatedAt = new DateTimeOffset(
                2025, 6, 20, 0, 0, 0, TimeSpan.Zero)
        },
        new ExternalDocument
        {
            Id = "SER-002",
            Vin = SampleVin,
            Name = "Repair Invoice",
            CreatedAt = new DateTimeOffset(
                2025, 8, 10, 0, 0, 0, TimeSpan.Zero)
        },
        new ExternalDocument
        {
            Id = "SER-003",
            Vin = SampleVin,
            Name = "Maintenance Report",
            CreatedAt = new DateTimeOffset(
                2025, 11, 15, 0, 0, 0, TimeSpan.Zero)
        }
    ];

    public static IReadOnlyList<ExternalDocument>
        GetSalesDocuments(string vin)
    {
        return SalesDocuments
            .Where(document => string.Equals(
                document.Vin,
                vin,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public static IReadOnlyList<ExternalDocument>
        GetServiceDocuments(string vin)
    {
        return ServiceDocuments
            .Where(document => string.Equals(
                document.Vin,
                vin,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
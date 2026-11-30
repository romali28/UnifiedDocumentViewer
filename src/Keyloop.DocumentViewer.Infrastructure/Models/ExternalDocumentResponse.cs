namespace Keyloop.DocumentViewer.Infrastructure.Models;

public class ExternalDocumentResponse
{
    public required string Id { get; init; }

    public required string Vin { get; init; }

    public required string Name { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
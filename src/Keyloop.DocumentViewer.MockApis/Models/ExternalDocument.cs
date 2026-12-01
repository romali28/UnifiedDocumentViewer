namespace Keyloop.DocumentViewer.MockApis.Models;

public class ExternalDocument
{
    public required string Id { get; init; }

    public required string Vin { get; init; }

    public required string Name { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
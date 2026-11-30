using Keyloop.DocumentViewer.Domain.Enums;

namespace Keyloop.DocumentViewer.Domain.Entities;

public class VehicleDocument
{
    public required string Id { get; init; }

    public required string Vin { get; init; }

    public required string Name { get; init; }

    public required DocumentSource Source { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
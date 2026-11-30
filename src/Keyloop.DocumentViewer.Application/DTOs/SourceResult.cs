using Keyloop.DocumentViewer.Domain.Entities;
using Keyloop.DocumentViewer.Domain.Enums;

namespace Keyloop.DocumentViewer.Application.DTOs;

public class SourceResult
{
    public required DocumentSource Source { get; init; }

    public required bool IsSuccess { get; init; }

    public IReadOnlyList<VehicleDocument> Documents
    {
        get;
        init;
    } = Array.Empty<VehicleDocument>();

    public string? ErrorMessage { get; init; }
}
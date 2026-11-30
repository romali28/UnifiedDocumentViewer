using Keyloop.DocumentViewer.Domain.Enums;

namespace Keyloop.DocumentViewer.Application.DTOs;

public class DocumentSearchResponse
{
    public required string Vin { get; init; }

    public required SearchStatus Status { get; init; }

    public int TotalDocuments => Documents.Count;

    public bool IsPartialResult =>
        Status == SearchStatus.PartialSuccess;

    public IReadOnlyList<DocumentSource> FailedSources
    {
        get;
        init;
    } = Array.Empty<DocumentSource>();

    public IReadOnlyList<DocumentDto> Documents
    {
        get;
        init;
    } = Array.Empty<DocumentDto>();
}
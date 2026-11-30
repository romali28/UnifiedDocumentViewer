using Keyloop.DocumentViewer.Domain.Enums;

namespace Keyloop.DocumentViewer.Domain.Entities;

public class SearchHistory
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Vin { get; init; }

    public required DateTimeOffset SearchedAt { get; init; }

    public required int TotalDocuments { get; init; }

    public required SearchStatus Status { get; init; }

    public required bool SalesSucceeded { get; init; }

    public required bool ServiceSucceeded { get; init; }

    public required long DurationMs { get; init; }
}
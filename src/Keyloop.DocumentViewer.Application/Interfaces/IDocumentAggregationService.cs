using Keyloop.DocumentViewer.Application.DTOs;

namespace Keyloop.DocumentViewer.Application.Interfaces;

public interface IDocumentAggregationService
{
    Task<DocumentSearchResponse> SearchAsync(
        DocumentSearchRequest request,
        CancellationToken cancellationToken);
}
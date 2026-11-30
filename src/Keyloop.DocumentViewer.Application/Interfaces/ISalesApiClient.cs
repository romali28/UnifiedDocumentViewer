using Keyloop.DocumentViewer.Domain.Entities;

namespace Keyloop.DocumentViewer.Application.Interfaces;

public interface ISalesApiClient
{
    Task<IReadOnlyList<VehicleDocument>> GetDocumentsAsync(
        string vin,
        CancellationToken cancellationToken);
}
using Keyloop.DocumentViewer.Domain.Entities;

namespace Keyloop.DocumentViewer.Application.Interfaces;

public interface IServiceApiClient
{
    Task<IReadOnlyList<VehicleDocument>> GetDocumentsAsync(
        string vin,
        CancellationToken cancellationToken);
}
using Keyloop.DocumentViewer.Domain.Entities;

namespace Keyloop.DocumentViewer.Domain;
public interface ISearchHistoryRepository
{
    Task AddAsync(
        SearchHistory searchHistory,
        CancellationToken cancellationToken);
}
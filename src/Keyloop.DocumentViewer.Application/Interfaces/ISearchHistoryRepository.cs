using Keyloop.DocumentViewer.Domain.Entities;

namespace Keyloop.DocumentViewer.Application.Interfaces;

public interface ISearchHistoryRepository
{
    Task AddAsync(
        SearchHistory searchHistory,
        CancellationToken cancellationToken);
}
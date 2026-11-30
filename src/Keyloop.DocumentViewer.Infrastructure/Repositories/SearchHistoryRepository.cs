using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Domain.Entities;
using Keyloop.DocumentViewer.Infrastructure.Persistence;

namespace Keyloop.DocumentViewer.Infrastructure.Repositories;

public class SearchHistoryRepository
    : ISearchHistoryRepository
{
    private readonly AppDbContext _dbContext;

    public SearchHistoryRepository(
        AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(
        SearchHistory searchHistory,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(searchHistory);
        cancellationToken.ThrowIfCancellationRequested();
        _dbContext.SearchHistories.Add(searchHistory);
        await _dbContext.SaveChangesAsync(
            cancellationToken);
    }
}

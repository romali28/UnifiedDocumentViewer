using Keyloop.DocumentViewer.Domain.Entities;
using Keyloop.DocumentViewer.Domain.Enums;
using Keyloop.DocumentViewer.Infrastructure.Repositories;
using Keyloop.DocumentViewer.Infrastructure.Persistence;
using Keyloop.DocumentViewer.IntegrationTests.Helpers;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Keyloop.DocumentViewer.IntegrationTests.Persistence;

public class SearchHistoryRepositoryTests
{
    private const string ValidVin =
        "1HGCM82633A004352";

    // Helper: Create search history records.

    private static SearchHistory CreateHistory(
        string vin = ValidVin,
        SearchStatus status = SearchStatus.Success,
        int totalDocuments = 6,
        bool salesSucceeded = true,
        bool serviceSucceeded = true,
        long durationMs = 1200,
        Guid? id = null)
    {
        return new SearchHistory
        {
            Id = id ?? Guid.NewGuid(),

            Vin = vin,

            SearchedAt = new DateTimeOffset(
                2025, 11, 15,
                10, 30, 0,
                TimeSpan.Zero),

            TotalDocuments = totalDocuments,

            Status = status,

            SalesSucceeded = salesSucceeded,

            ServiceSucceeded = serviceSucceeded,

            DurationMs = durationMs
        };
    }

    // Test 01: Verify actual database migrations.

    [Fact]
    public async Task Database_WhenCreated_AppliesMigrations()
    {
        // Arrange

        await using var database =
            await SqliteTestDatabase.CreateAsync();

        await using var context =
            database.CreateContext();

        // Act

        var appliedMigrations =
            await context.Database
                .GetAppliedMigrationsAsync();

        var pendingMigrations =
            await context.Database
                .GetPendingMigrationsAsync();

        bool canConnect =
            await context.Database.CanConnectAsync();

        // Assert

        Assert.True(canConnect);

        Assert.True(
            File.Exists(database.DatabasePath));

        Assert.NotEmpty(appliedMigrations);

        Assert.Empty(pendingMigrations);

        Assert.Contains(
            appliedMigrations,
            migration =>
                migration.EndsWith(
                    "_InitialCreate",
                    StringComparison.Ordinal));

        Assert.Empty(
            await context.SearchHistories.ToListAsync());
    }

    // Test 02: Persist successful search history.

    [Fact]
    public async Task AddAsync_WhenSearchIsSuccessful_PersistsAllProperties()
    {
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var history = CreateHistory();

        // Write using one DbContext.

        await using (var writeContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    writeContext);

            await repository.AddAsync(
                history,
                CancellationToken.None);
        }

        // Read using a different DbContext.

        await using var readContext =
            database.CreateContext();

        var savedHistory =
            await readContext.SearchHistories
                .AsNoTracking()
                .SingleAsync();

        Assert.Equal(
            history.Id,
            savedHistory.Id);

        Assert.Equal(
            history.Vin,
            savedHistory.Vin);

        Assert.Equal(
            history.SearchedAt,
            savedHistory.SearchedAt);

        Assert.Equal(
            history.TotalDocuments,
            savedHistory.TotalDocuments);

        Assert.Equal(
            SearchStatus.Success,
            savedHistory.Status);

        Assert.True(savedHistory.SalesSucceeded);

        Assert.True(savedHistory.ServiceSucceeded);

        Assert.Equal(
            history.DurationMs,
            savedHistory.DurationMs);
    }

    // Test 03: Persist partial search history.

    [Fact]
    public async Task AddAsync_WhenSearchIsPartial_PersistsCorrectFailureFlags()
    {
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var history = CreateHistory(
            status: SearchStatus.PartialSuccess,
            totalDocuments: 3,
            salesSucceeded: false,
            serviceSucceeded: true);

        await using (var writeContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    writeContext);

            await repository.AddAsync(
                history,
                CancellationToken.None);
        }

        await using var readContext =
            database.CreateContext();

        var savedHistory =
            await readContext.SearchHistories
                .AsNoTracking()
                .SingleAsync();

        Assert.Equal(
            SearchStatus.PartialSuccess,
            savedHistory.Status);

        Assert.Equal(
            3,
            savedHistory.TotalDocuments);

        Assert.False(savedHistory.SalesSucceeded);

        Assert.True(savedHistory.ServiceSucceeded);
    }

    // Test 04: Persist completely failed search.

    [Fact]
    public async Task AddAsync_WhenSearchFails_PersistsFailedStatus()
    {
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var history = CreateHistory(
            status: SearchStatus.Failed,
            totalDocuments: 0,
            salesSucceeded: false,
            serviceSucceeded: false);

        await using (var writeContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    writeContext);

            await repository.AddAsync(
                history,
                CancellationToken.None);
        }

        await using var readContext =
            database.CreateContext();

        var savedHistory =
            await readContext.SearchHistories
                .AsNoTracking()
                .SingleAsync();

        Assert.Equal(
            SearchStatus.Failed,
            savedHistory.Status);

        Assert.Equal(
            0,
            savedHistory.TotalDocuments);

        Assert.False(savedHistory.SalesSucceeded);

        Assert.False(savedHistory.ServiceSucceeded);
    }

    // Test 05: Multiple searches for the same VIN.

    [Fact]
    public async Task AddAsync_WhenSameVinIsSearchedMultipleTimes_PreservesAllRecords()
    {
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var firstHistory = CreateHistory();

        var secondHistory = CreateHistory(
            status: SearchStatus.PartialSuccess,
            totalDocuments: 3,
            salesSucceeded: false,
            serviceSucceeded: true);

        var thirdHistory = CreateHistory(
            status: SearchStatus.Failed,
            totalDocuments: 0,
            salesSucceeded: false,
            serviceSucceeded: false);

        await using (var writeContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    writeContext);

            await repository.AddAsync(
                firstHistory,
                CancellationToken.None);

            await repository.AddAsync(
                secondHistory,
                CancellationToken.None);

            await repository.AddAsync(
                thirdHistory,
                CancellationToken.None);
        }

        await using var readContext =
            database.CreateContext();

        var histories =
            await readContext.SearchHistories
                .AsNoTracking()
                .Where(history =>
                    history.Vin == ValidVin)
                .ToListAsync();

        Assert.Equal(3, histories.Count);

        Assert.Equal(
            3,
            histories.Select(history => history.Id)
                .Distinct()
                .Count());

        Assert.Contains(
            histories,
            history =>
                history.Status == SearchStatus.Success);

        Assert.Contains(
            histories,
            history =>
                history.Status ==
                    SearchStatus.PartialSuccess);

        Assert.Contains(
            histories,
            history =>
                history.Status == SearchStatus.Failed);
    }

    // Test 06: Verify file-backed persistence
    // after reopening the database connection.

    [Fact]
    public async Task Database_WhenConnectionIsReopened_RetainsPersistedHistory()
    {
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var history = CreateHistory();

        await using (var writeContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    writeContext);

            await repository.AddAsync(
                history,
                CancellationToken.None);
        }

        Assert.True(
            File.Exists(database.DatabasePath));

        // Create fresh options and a new context
        // pointing to the existing database file.

        var connectionString =
            new SqliteConnectionStringBuilder
            {
                DataSource = database.DatabasePath,
                Pooling = false
            }.ToString();

        var options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(connectionString)
                .Options;

        await using var reopenedContext =
            new AppDbContext(options);

        var persistedHistory =
            await reopenedContext.SearchHistories
                .AsNoTracking()
                .SingleAsync(
                    record => record.Id == history.Id);

        Assert.Equal(
            history.Id,
            persistedHistory.Id);

        Assert.Equal(
            history.Vin,
            persistedHistory.Vin);

        Assert.Equal(
            history.TotalDocuments,
            persistedHistory.TotalDocuments);
    }

    // Test 07: Database VIN length constraint.

    [Fact]
    public async Task AddAsync_WhenVinLengthIsInvalid_RejectsRecord()
    {
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var history = CreateHistory(
            vin: "ABC123");

        await using (var writeContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    writeContext);

            var exception =
                await Assert.ThrowsAsync<DbUpdateException>(
                    () => repository.AddAsync(
                        history,
                        CancellationToken.None));

            var sqliteException =
                Assert.IsType<SqliteException>(
                    exception.InnerException);

            // SQLITE_CONSTRAINT_CHECK = 275.

            Assert.Equal(
                275,
                sqliteException.SqliteExtendedErrorCode);
        }

        await using var readContext =
            database.CreateContext();

        Assert.Empty(
            await readContext.SearchHistories
                .ToListAsync());
    }

    // Test 08: Reject negative document count.

    [Fact]
    public async Task AddAsync_WhenDocumentCountIsNegative_RejectsRecord()
    {
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var history = CreateHistory(
            totalDocuments: -1);

        await using (var writeContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    writeContext);

            var exception =
                await Assert.ThrowsAsync<DbUpdateException>(
                    () => repository.AddAsync(
                        history,
                        CancellationToken.None));

            var sqliteException =
                Assert.IsType<SqliteException>(
                    exception.InnerException);

            Assert.Equal(
                275,
                sqliteException.SqliteExtendedErrorCode);
        }

        await using var readContext =
            database.CreateContext();

        Assert.Empty(
            await readContext.SearchHistories
                .ToListAsync());
    }

    // Test 09: Reject negative search duration.

    [Fact]
    public async Task AddAsync_WhenDurationIsNegative_RejectsRecord()
    {
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var history = CreateHistory(
            durationMs: -100);

        await using (var writeContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    writeContext);

            var exception =
                await Assert.ThrowsAsync<DbUpdateException>(
                    () => repository.AddAsync(
                        history,
                        CancellationToken.None));

            var sqliteException =
                Assert.IsType<SqliteException>(
                    exception.InnerException);

            Assert.Equal(
                275,
                sqliteException.SqliteExtendedErrorCode);
        }

        await using var readContext =
            database.CreateContext();

        Assert.Empty(
            await readContext.SearchHistories
                .ToListAsync());
    }

    // Test 10: Reject unsupported SearchStatus values.

    [Fact]
    public async Task AddAsync_WhenSearchStatusIsInvalid_RejectsRecord()
    {
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var history = CreateHistory(
            status: (SearchStatus)99);

        await using (var writeContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    writeContext);

            var exception =
                await Assert.ThrowsAsync<DbUpdateException>(
                    () => repository.AddAsync(
                        history,
                        CancellationToken.None));

            var sqliteException =
                Assert.IsType<SqliteException>(
                    exception.InnerException);

            Assert.Equal(
                275,
                sqliteException.SqliteExtendedErrorCode);
        }

        await using var readContext =
            database.CreateContext();

        Assert.Empty(
            await readContext.SearchHistories
                .ToListAsync());
    }

    // Test 11: Reject duplicate primary keys.

    [Fact]
    public async Task AddAsync_WhenPrimaryKeyAlreadyExists_RejectsDuplicate()
    {
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        Guid existingId = Guid.NewGuid();

        var firstHistory = CreateHistory(
            id: existingId);

        var duplicateHistory = CreateHistory(
            id: existingId);

        // Save the original record.

        await using (var firstContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    firstContext);

            await repository.AddAsync(
                firstHistory,
                CancellationToken.None);
        }

        // Use a new context so the database,
        // rather than EF change tracking,
        // rejects the duplicate key.

        await using (var secondContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    secondContext);

            var exception =
                await Assert.ThrowsAsync<DbUpdateException>(
                    () => repository.AddAsync(
                        duplicateHistory,
                        CancellationToken.None));

            var sqliteException =
                Assert.IsType<SqliteException>(
                    exception.InnerException);

            // SQLITE_CONSTRAINT_PRIMARYKEY = 1555.

            Assert.Equal(
                1555,
                sqliteException.SqliteExtendedErrorCode);
        }

        await using var readContext =
            database.CreateContext();

        Assert.Equal(
            1,
            await readContext.SearchHistories.CountAsync());
    }

    // Test 12: Verify pre-cancelled persistence.

    [Fact]
    public async Task AddAsync_WhenCancellationIsRequested_DoesNotInsertRecord()
    {
        await using var database =
            await SqliteTestDatabase.CreateAsync();

        var history = CreateHistory();

        using var cancellationSource =
            new CancellationTokenSource();

        cancellationSource.Cancel();

        await using (var writeContext =
            database.CreateContext())
        {
            var repository =
                new SearchHistoryRepository(
                    writeContext);

            await Assert.ThrowsAnyAsync<
                OperationCanceledException>(
                () => repository.AddAsync(
                    history,
                    cancellationSource.Token));
        }

        await using var readContext =
            database.CreateContext();

        Assert.Empty(
            await readContext.SearchHistories
                .ToListAsync());
    }
}

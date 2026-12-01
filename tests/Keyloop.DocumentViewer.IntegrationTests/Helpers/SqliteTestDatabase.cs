using Keyloop.DocumentViewer.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Keyloop.DocumentViewer.IntegrationTests.Helpers;

public sealed class SqliteTestDatabase : IAsyncDisposable
{
    private readonly string _databaseDirectory;

    private readonly string _databasePath;

    private readonly DbContextOptions<AppDbContext> _options;

    private SqliteTestDatabase()
    {
        _databaseDirectory = Path.Combine(
            Path.GetTempPath(),
            "Keyloop.DocumentViewer.Tests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(
            _databaseDirectory);

        _databasePath = Path.Combine(
            _databaseDirectory,
            "documentviewer-test.db");

        var connectionString =
            new SqliteConnectionStringBuilder
            {
                DataSource = _databasePath,
                Pooling = false
            }.ToString();

        _options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(connectionString)
                .Options;
    }

    public string DatabasePath => _databasePath;

    // Create an isolated SQLite database and apply
    // the actual application migrations.

    public static async Task<SqliteTestDatabase> CreateAsync()
    {
        var database = new SqliteTestDatabase();

        try
        {
            await using var context =
                database.CreateContext();

            await context.Database.MigrateAsync();

            return database;
        }
        catch
        {
            await database.DisposeAsync();

            throw;
        }
    }

    // Create an independent DbContext instance.

    public AppDbContext CreateContext()
    {
        return new AppDbContext(_options);
    }

    // Remove the temporary database after testing.

    public ValueTask DisposeAsync()
    {
        if (Directory.Exists(_databaseDirectory))
        {
            Directory.Delete(
                _databaseDirectory,
                recursive: true);
        }

        return ValueTask.CompletedTask;
    }
}

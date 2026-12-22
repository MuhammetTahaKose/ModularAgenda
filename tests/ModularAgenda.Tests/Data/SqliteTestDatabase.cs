using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ModularAgenda.Data;

namespace ModularAgenda.Tests.Data;

/// <summary>
/// Testler için bellekte çalışan SQLite veritabanı. Bağlantı kapanınca silindiği için test
/// boyunca açık tutulur. Her CreateContext önbelleği boş yeni bir context verir; böylece
/// testler kayıtları gerçekten veritabanından okur.
/// </summary>
internal sealed class SqliteTestDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    private SqliteTestDatabase() => _connection.Open();

    public static SqliteTestDatabase CreateEmpty() => new();

    public static SqliteTestDatabase CreateMigrated()
    {
        var database = new SqliteTestDatabase();
        using AppDbContext context = database.CreateContext();
        context.Database.Migrate();
        return database;
    }

    public AppDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ModularAgenda.Core.Domain;
using ModularAgenda.Data;

namespace ModularAgenda.Tests.Data;

public class CalendarEventMigrationTests : IDisposable
{
    private const string MigrationName = "ChangeEventToSingleDayWithTimes";

    private readonly SqliteTestDatabase _database = SqliteTestDatabase.CreateEmpty();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task ChangeEventToSingleDayWithTimes_WithOldEvent_KeepsDateAndUsesDefaultTimes()
    {
        // Arrange: veritabanı bu migration'dan bir öncekine kadar kurulur, eski biçimde etkinlik eklenir
        var id = Guid.NewGuid();
        const string title = "Eski etkinlik";
        var startDate = new DateOnly(2026, 12, 15);
        var nowUtc = DateTime.UtcNow;
        using (AppDbContext context = _database.CreateContext())
        {
            List<string> migrations = context.Database.GetMigrations().ToList();
            int index = migrations.FindIndex(m => m.EndsWith("_" + MigrationName, StringComparison.Ordinal));
            await context.GetService<IMigrator>().MigrateAsync(migrations[index - 1]);
            await context.Database.ExecuteSqlAsync(
                $"""
                INSERT INTO CalendarEvents (Id, Title, StartDate, EndDate, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
                VALUES ({id}, {title}, {startDate}, {startDate.AddDays(2)}, {nowUtc}, {nowUtc}, 0)
                """);
        }

        // Act
        using AppDbContext upgraded = _database.CreateContext();
        await upgraded.Database.MigrateAsync();

        // Assert: eski başlangıç günü Date olarak kalır, saatler 09:00–10:00, renk Blue
        CalendarEvent saved = Assert.Single(await upgraded.CalendarEvents.ToListAsync());
        Assert.Equal(id, saved.Id);
        Assert.Equal(title, saved.Title);
        Assert.Equal(startDate, saved.Date);
        Assert.Equal(new TimeOnly(9, 0), saved.StartTime);
        Assert.Equal(new TimeOnly(10, 0), saved.EndTime);
        Assert.Null(saved.Category);
        Assert.Equal(EventColor.Blue, saved.Color);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ModularAgenda.Core.Domain;
using ModularAgenda.Data;

namespace ModularAgenda.Tests.Data;

public class DatabaseInitializerTests : IDisposable
{
    private readonly SqliteTestDatabase _database = SqliteTestDatabase.CreateEmpty();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task InitializeAsync_WithEmptyDatabase_AppliesAllMigrations()
    {
        // Arrange
        using AppDbContext context = _database.CreateContext();

        // Act
        await DatabaseInitializer.InitializeAsync(context);

        // Assert
        Assert.Empty(await context.Database.GetPendingMigrationsAsync());
        Assert.Empty(await context.Notes.ToListAsync());
    }

    [Fact]
    public async Task InitializeAsync_CalledTwice_KeepsData()
    {
        // Arrange
        var note = new Note(new DateOnly(2026, 12, 3), "Annemi ara");
        using (AppDbContext context = _database.CreateContext())
        {
            await DatabaseInitializer.InitializeAsync(context);
            context.Notes.Add(note);
            await context.SaveChangesAsync();
        }

        // Act: uygulamanın ikinci açılışı
        using AppDbContext secondContext = _database.CreateContext();
        await DatabaseInitializer.InitializeAsync(secondContext);

        // Assert
        Assert.Equal(note.Id, Assert.Single(await secondContext.Notes.ToListAsync()).Id);
    }

    [Fact]
    public async Task InitializeAsync_WithDatabaseFromFirstPrototype_UpgradesAndKeepsNotes()
    {
        // Arrange: EnsureCreated ile oluşmuş eski veritabanı; tablolar var, migration geçmişi yok
        var note = new Note(new DateOnly(2026, 11, 25), "Eski sürümden kalan not");
        using (AppDbContext context = _database.CreateContext())
        {
            string initialCreate = context.Database.GetMigrations().First();
            await context.GetService<IMigrator>().MigrateAsync(initialCreate);
            await context.Database.ExecuteSqlRawAsync("DROP TABLE __EFMigrationsHistory");
            await InsertOldNoteAsync(context, note);
        }

        // Act
        using AppDbContext upgraded = _database.CreateContext();
        await DatabaseInitializer.InitializeAsync(upgraded);

        // Assert
        Assert.Empty(await upgraded.Database.GetPendingMigrationsAsync());
        Assert.Equal(note.Text, Assert.Single(await upgraded.Notes.ToListAsync()).Text);
    }

    [Fact]
    public async Task InitializeAsync_WithEnsureCreatedDatabaseThatHasIndexes_KeepsNotes()
    {
        // Arrange: index'ler eklendikten sonra EnsureCreated ile oluşmuş veritabanı
        var note = new Note(new DateOnly(2026, 12, 13), "EnsureCreated ile kaydedilen not");
        using (AppDbContext context = _database.CreateContext())
        {
            string addQueryIndexes = context.Database.GetMigrations().ElementAt(1);
            await context.GetService<IMigrator>().MigrateAsync(addQueryIndexes);
            await context.Database.ExecuteSqlRawAsync("DROP TABLE __EFMigrationsHistory");
            await InsertOldNoteAsync(context, note);
        }

        // Act
        using AppDbContext upgraded = _database.CreateContext();
        await DatabaseInitializer.InitializeAsync(upgraded);

        // Assert
        Assert.Empty(await upgraded.Database.GetPendingMigrationsAsync());
        Assert.Equal(note.Text, Assert.Single(await upgraded.Notes.ToListAsync()).Text);
    }

    [Fact]
    public async Task InitializeAsync_WithDatabaseBeforeBackendSprint_UpgradesAndKeepsNotes()
    {
        // Arrange: backend sprintinden önceki son sürümün veritabanı; migration geçmişi var
        var note = new Note(new DateOnly(2026, 12, 22), "Sprintten önce kaydedilen not");
        using (AppDbContext context = _database.CreateContext())
        {
            await context.GetService<IMigrator>().MigrateAsync("AddNoteTargetAndReminderTimes");
            await InsertOldNoteAsync(context, note);
        }

        // Act
        using AppDbContext upgraded = _database.CreateContext();
        await DatabaseInitializer.InitializeAsync(upgraded);

        // Assert
        Assert.Empty(await upgraded.Database.GetPendingMigrationsAsync());
        Note saved = Assert.Single(await upgraded.Notes.ToListAsync());
        Assert.Equal(note.Id, saved.Id);
        Assert.Equal(note.Date, saved.Date);
        Assert.Equal(note.Text, saved.Text);
    }

    // Eski tabloda yeni sütunlar olmadığı için not, o günkü sütunlarla SQL ile eklenir.
    private static Task<int> InsertOldNoteAsync(AppDbContext context, Note note) =>
        context.Database.ExecuteSqlAsync(
            $"""
            INSERT INTO Notes (Id, Date, Text, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
            VALUES ({note.Id}, {note.Date}, {note.Text}, {note.CreatedAtUtc}, {note.UpdatedAtUtc}, 0)
            """);

    [Fact]
    public void Model_HasNoChangesWithoutMigration()
    {
        using AppDbContext context = _database.CreateContext();

        Assert.False(
            context.Database.HasPendingModelChanges(),
            "Model değişmiş ama migration eklenmemiş. Çalıştırın: dotnet ef migrations add <MigrationAdi> " +
            "-p src/ModularAgenda.Data -s src/ModularAgenda.Data");
    }
}

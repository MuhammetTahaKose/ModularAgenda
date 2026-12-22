using Microsoft.EntityFrameworkCore;
using ModularAgenda.Core.Domain;
using ModularAgenda.Data;
using ModularAgenda.Data.Repositories;

namespace ModularAgenda.Tests.Data;

/// <summary>Bütün repository'lerin paylaştığı EfRepository davranışı (Habit üzerinden).</summary>
public class EfRepositoryTests : IDisposable
{
    private readonly SqliteTestDatabase _database = SqliteTestDatabase.CreateMigrated();
    private readonly AppDbContext _context;
    private readonly EfRepository<Habit> _repository;

    public EfRepositoryTests()
    {
        _context = _database.CreateContext();
        _repository = new EfRepository<Habit>(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _database.Dispose();
    }

    [Fact]
    public async Task AddAsync_ThenReadFromNewContext_KeepsAllFields()
    {
        // Arrange
        var habit = new Habit { Name = "Kitap oku" };

        // Act
        await _repository.AddAsync(habit);

        // Assert
        using AppDbContext readContext = _database.CreateContext();
        Habit? saved = await new EfRepository<Habit>(readContext).GetByIdAsync(habit.Id);
        Assert.NotNull(saved);
        Assert.Equal(habit.Name, saved.Name);
        Assert.Equal(habit.CreatedAtUtc, saved.CreatedAtUtc);
        Assert.Equal(habit.UpdatedAtUtc, saved.UpdatedAtUtc);
    }

    [Fact]
    public async Task GetByIdAsync_FromNewContext_ReturnsTimestampsAsUtc()
    {
        // Arrange
        var habit = new Habit { Name = "Kitap oku" };
        await _repository.AddAsync(habit);

        // Act
        using AppDbContext readContext = _database.CreateContext();
        Habit? saved = await new EfRepository<Habit>(readContext).GetByIdAsync(habit.Id);

        // Assert
        Assert.NotNull(saved);
        Assert.Equal(DateTimeKind.Utc, saved.CreatedAtUtc.Kind);
        Assert.Equal(DateTimeKind.Utc, saved.UpdatedAtUtc.Kind);
    }

    [Fact]
    public async Task UpdateAsync_WithItemFromAnotherContext_SavesChange()
    {
        // Arrange
        var habit = new Habit { Name = "Kitap oku" };
        await _repository.AddAsync(habit);
        habit.Name = "Spor yap";

        // Act
        using (AppDbContext updateContext = _database.CreateContext())
            await new EfRepository<Habit>(updateContext).UpdateAsync(habit);

        // Assert
        using AppDbContext readContext = _database.CreateContext();
        Habit only = Assert.Single(await new EfRepository<Habit>(readContext).GetAllAsync());
        Assert.Equal("Spor yap", only.Name);
    }

    [Fact]
    public async Task DeletedItem_IsHiddenButStaysInDatabase()
    {
        // Arrange
        var habit = new Habit { Name = "Silinecek" };
        await _repository.AddAsync(habit);

        // Act
        habit.Delete();
        await _repository.UpdateAsync(habit);

        // Assert: hiçbir metot döndürmez, satır ise işaretli olarak durur (K2.5, K6.1)
        Assert.Null(await _repository.GetByIdAsync(habit.Id));
        Assert.Empty(await _repository.GetAllAsync());
        using AppDbContext readContext = _database.CreateContext();
        Assert.True(Assert.Single(readContext.Habits.IgnoreQueryFilters().ToList()).IsDeleted);
    }
}

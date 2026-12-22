using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Services;
using ModularAgenda.Data;
using ModularAgenda.Data.Repositories;

namespace ModularAgenda.Tests.Data;

/// <summary>Görev, etkinlik ve hatırlatıcı repository'lerinin türe özel sorguları.</summary>
public class EfSpecificRepositoryTests : IDisposable
{
    private readonly SqliteTestDatabase _database = SqliteTestDatabase.CreateMigrated();
    private readonly AppDbContext _context;

    public EfSpecificRepositoryTests() => _context = _database.CreateContext();

    public void Dispose()
    {
        _context.Dispose();
        _database.Dispose();
    }

    private static DateOnly Dec(int day) => new(2026, 12, day);

    [Fact]
    public async Task Todo_GetByDueDateRangeAsync_IncludesBoundariesAndSkipsOthers()
    {
        // Arrange: aralık 10–20 Aralık
        var repository = new EfTodoRepository(_context);
        var deleted = new TodoItem { Title = "Silinmiş", DueDate = Dec(15) };
        deleted.Delete();
        foreach (TodoItem todo in new[]
                 {
                     new TodoItem { Title = "Önce", DueDate = Dec(9) },
                     new TodoItem { Title = "İlk gün", DueDate = Dec(10) },
                     new TodoItem { Title = "Son gün", DueDate = Dec(20) },
                     new TodoItem { Title = "Sonra", DueDate = Dec(21) },
                     new TodoItem { Title = "Tarihsiz" },
                     deleted
                 })
            await repository.AddAsync(todo);

        // Act
        IReadOnlyList<TodoItem> result = await repository.GetByDueDateRangeAsync(Dec(10), Dec(20));

        // Assert
        Assert.Equal(new[] { "İlk gün", "Son gün" }, result.OrderBy(t => t.DueDate).Select(t => t.Title));
    }

    [Fact]
    public async Task Todo_WithoutDueDate_IsListedAndStaysWithoutDueDate()
    {
        // Arrange
        await new EfTodoRepository(_context).AddAsync(new TodoItem { Title = "Rapor yaz" });

        // Act
        using AppDbContext readContext = _database.CreateContext();
        IReadOnlyList<TodoItem> all = await new EfTodoRepository(readContext).GetAllAsync();

        // Assert
        TodoItem saved = Assert.Single(all);
        Assert.Equal("Rapor yaz", saved.Title);
        Assert.Null(saved.DueDate);
    }

    [Fact]
    public async Task CalendarEvent_GetByDateRangeAsync_IncludesBoundariesAndSkipsOthers()
    {
        // Arrange: aralık 10–20 Aralık
        var repository = new EfCalendarEventRepository(_context);
        var deleted = new CalendarEvent { Title = "Silinmiş", StartDate = Dec(15), EndDate = Dec(15) };
        deleted.Delete();
        foreach (CalendarEvent calendarEvent in new[]
                 {
                     new CalendarEvent { Title = "Önce", StartDate = Dec(9), EndDate = Dec(9) },
                     new CalendarEvent { Title = "İlk gün", StartDate = Dec(10), EndDate = Dec(10) },
                     new CalendarEvent { Title = "Son gün", StartDate = Dec(20), EndDate = Dec(22) },
                     new CalendarEvent { Title = "Sonra", StartDate = Dec(21), EndDate = Dec(21) },
                     deleted
                 })
            await repository.AddAsync(calendarEvent);

        // Act
        IReadOnlyList<CalendarEvent> result = await repository.GetByDateRangeAsync(Dec(10), Dec(20));

        // Assert
        Assert.Equal(new[] { "İlk gün", "Son gün" }, result.OrderBy(e => e.StartDate).Select(e => e.Title));
    }

    [Fact]
    public async Task Reminder_GetByTargetAsync_ReturnsOnlyThatTargetWithItsOwnType()
    {
        // Arrange
        var todo = new TodoItem { Title = "Rapor yaz" };
        var habit = new Habit { Name = "Kitap oku" };
        var timeUtc = new DateTime(2026, 12, 3, 11, 0, 0, DateTimeKind.Utc);
        var oneTime = new OneTimeReminder(todo, timeUtc);
        var deleted = new OneTimeReminder(todo, timeUtc);
        deleted.Delete();
        var daily = new DailyReminder(habit, new TimeOnly(21, 0));
        var repository = new EfReminderRepository(_context);
        foreach (Reminder reminder in new Reminder[] { oneTime, daily, deleted })
            await repository.AddAsync(reminder);

        // Act
        using AppDbContext readContext = _database.CreateContext();
        var readRepository = new EfReminderRepository(readContext);
        IReadOnlyList<Reminder> ofTodo = await readRepository.GetByTargetAsync(todo.Id);
        IReadOnlyList<Reminder> ofHabit = await readRepository.GetByTargetAsync(habit.Id);

        // Assert: iki tür aynı tabloda durur ama kendi türüyle ve zamanıyla geri okunur
        var savedOneTime = Assert.IsType<OneTimeReminder>(Assert.Single(ofTodo));
        Assert.Equal(timeUtc, savedOneTime.TimeUtc);
        Assert.Equal(DateTimeKind.Utc, savedOneTime.TimeUtc.Kind);
        Assert.Equal(new TimeOnly(21, 0), Assert.IsType<DailyReminder>(Assert.Single(ofHabit)).Time);
    }

    [Fact]
    public async Task Note_GetByTargetAsync_ReturnsOnlyNotesOfThatTarget()
    {
        // Arrange
        var todo = new TodoItem { Title = "Rapor yaz" };
        var linked = new Note(todo, "Kaynakları ekle");
        var repository = new EfNoteRepository(_context);
        await repository.AddAsync(linked);
        await repository.AddAsync(new Note(new CalendarEvent(), "Başka kayda bağlı"));
        await repository.AddAsync(new Note(Dec(15), "Güne bağlı"));

        // Act
        using AppDbContext readContext = _database.CreateContext();
        var readRepository = new EfNoteRepository(readContext);
        IReadOnlyList<Note> ofTodo = await readRepository.GetByTargetAsync(todo.Id);
        IReadOnlyList<Note> inMonth = await readRepository.GetByDateRangeAsync(Dec(1), Dec(31));

        // Assert: göreve bağlı not takvimde görünmez
        Assert.Equal(linked.Id, Assert.Single(ofTodo).Id);
        Assert.Equal("Güne bağlı", Assert.Single(inMonth).Text);
    }

    [Fact]
    public async Task DeletingTodo_AlsoDeletesItsNotesAndReminders()
    {
        // Arrange
        var todos = new EfTodoRepository(_context);
        var notes = new EfNoteRepository(_context);
        var reminders = new EfReminderRepository(_context);
        var service = new TodoService(todos, new LinkedItemsCleaner(notes, reminders));
        var todo = new TodoItem { Title = "Rapor yaz" };
        await service.AddAsync(todo);
        await notes.AddAsync(new Note(todo, "Kaynakları ekle"));
        await reminders.AddAsync(new OneTimeReminder(todo, DateTime.UtcNow.AddDays(1)));

        // Act
        await service.DeleteAsync(todo);

        // Assert
        Assert.Empty(await todos.GetAllAsync());
        Assert.Empty(await notes.GetAllAsync());
        Assert.Empty(await reminders.GetAllAsync());
    }
}

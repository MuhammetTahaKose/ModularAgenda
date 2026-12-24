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

    private static readonly TimeOnly Nine = new(9, 0);
    private static readonly TimeOnly Ten = new(10, 0);

    private static DateOnly Dec(int day) => new(2026, 12, day);

    [Fact]
    public async Task Todo_GetByDueDateRangeAsync_IncludesBoundariesAndSkipsOthers()
    {
        // Arrange: aralık 10–20 Aralık
        var repository = new EfTodoRepository(_context);
        var deleted = new TodoItem("Silinmiş", dueDate: Dec(15));
        deleted.Delete();
        foreach (TodoItem todo in new[]
                 {
                     new TodoItem("Önce", dueDate: Dec(9)),
                     new TodoItem("İlk gün", dueDate: Dec(10)),
                     new TodoItem("Son gün", dueDate: Dec(20)),
                     new TodoItem("Sonra", dueDate: Dec(21)),
                     new TodoItem("Tarihsiz"),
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
        await new EfTodoRepository(_context).AddAsync(new TodoItem("Rapor yaz"));

        // Act
        using AppDbContext readContext = _database.CreateContext();
        IReadOnlyList<TodoItem> all = await new EfTodoRepository(readContext).GetAllAsync();

        // Assert
        TodoItem saved = Assert.Single(all);
        Assert.Equal("Rapor yaz", saved.Title);
        Assert.Null(saved.DueDate);
    }

    [Fact]
    public async Task Todo_WithSubTasks_ChangesAreKeptAfterReading()
    {
        // Arrange: iki alt görevli görev kaydedilir
        var todo = new TodoItem("Rapor yaz", Priority.High, Dec(20));
        SubTask sources = todo.AddSubTask("Kaynakları topla");
        todo.AddSubTask("Taslağı yaz");
        await new EfTodoRepository(_context).AddAsync(todo);

        // Act: başka bir context'te okunur, biri tamamlanır ve kaydedilir
        using (AppDbContext editContext = _database.CreateContext())
        {
            var editRepository = new EfTodoRepository(editContext);
            TodoItem loaded = (await editRepository.GetByIdAsync(todo.Id))!;
            loaded.CompleteSubTask(sources.Id);
            await editRepository.UpdateAsync(loaded);
        }

        // Assert: üçüncü bir context'te değişiklik veritabanından okunur
        using AppDbContext readContext = _database.CreateContext();
        TodoItem saved = (await new EfTodoRepository(readContext).GetByIdAsync(todo.Id))!;
        Assert.Equal(Priority.High, saved.Priority);
        Assert.Equal(2, saved.SubTasks.Count);
        Assert.True(saved.SubTasks.Single(s => s.Id == sources.Id).IsCompleted);
        Assert.False(saved.SubTasks.Single(s => s.Id != sources.Id).IsCompleted);
    }

    [Fact]
    public async Task Todo_AddingAndRemovingSubTasksOfSavedTodo_IsKeptAfterReading()
    {
        // Arrange
        var repository = new EfTodoRepository(_context);
        var todo = new TodoItem("Rapor yaz");
        SubTask draft = todo.AddSubTask("Taslağı yaz");
        await repository.AddAsync(todo);

        // Act: kayıtlı göreve yeni alt görev eklenir, eskisi silinir
        todo.AddSubTask("Kaynakları topla");
        todo.RemoveSubTask(draft.Id);
        await repository.UpdateAsync(todo);

        // Assert
        using AppDbContext readContext = _database.CreateContext();
        TodoItem saved = (await new EfTodoRepository(readContext).GetByIdAsync(todo.Id))!;
        Assert.Equal("Kaynakları topla", Assert.Single(saved.SubTasks).Title);
    }

    [Fact]
    public async Task CalendarEvent_GetByDateRangeAsync_IncludesBoundariesAndSkipsOthers()
    {
        // Arrange: aralık 10–20 Aralık
        var repository = new EfCalendarEventRepository(_context);
        var deleted = new CalendarEvent("Silinmiş", Dec(15), Nine, Ten);
        deleted.Delete();
        foreach (CalendarEvent calendarEvent in new[]
                 {
                     new CalendarEvent("Önce", Dec(9), Nine, Ten),
                     new CalendarEvent("İlk gün", Dec(10), Nine, Ten),
                     new CalendarEvent("Son gün", Dec(20), Nine, Ten),
                     new CalendarEvent("Sonra", Dec(21), Nine, Ten),
                     deleted
                 })
            await repository.AddAsync(calendarEvent);

        // Act
        IReadOnlyList<CalendarEvent> result = await repository.GetByDateRangeAsync(Dec(10), Dec(20));

        // Assert
        Assert.Equal(new[] { "İlk gün", "Son gün" }, result.OrderBy(e => e.Date).Select(e => e.Title));
    }

    [Fact]
    public async Task CalendarEvent_SavedAndReadBack_KeepsTimesCategoryAndColor()
    {
        // Arrange
        var meeting = new CalendarEvent("Proje toplantısı", Dec(15), new TimeOnly(14, 30), new TimeOnly(15, 45),
                                        "Okul", EventColor.Green);
        await new EfCalendarEventRepository(_context).AddAsync(meeting);

        // Act
        using AppDbContext readContext = _database.CreateContext();
        CalendarEvent saved = (await new EfCalendarEventRepository(readContext).GetByIdAsync(meeting.Id))!;

        // Assert
        Assert.Equal(Dec(15), saved.Date);
        Assert.Equal(new TimeOnly(14, 30), saved.StartTime);
        Assert.Equal(new TimeOnly(15, 45), saved.EndTime);
        Assert.Equal("Okul", saved.Category);
        Assert.Equal(EventColor.Green, saved.Color);
    }

    [Fact]
    public async Task Reminder_GetByTargetAsync_ReturnsOnlyThatTargetWithItsOwnType()
    {
        // Arrange
        var todo = new TodoItem("Rapor yaz");
        var habit = new Habit("Kitap oku");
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
        var todo = new TodoItem("Rapor yaz");
        var linked = new Note(todo, "Kaynakları ekle");
        var repository = new EfNoteRepository(_context);
        await repository.AddAsync(linked);
        await repository.AddAsync(new Note(new CalendarEvent("Toplantı", Dec(3), Nine, Ten), "Başka kayda bağlı"));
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
        var todo = new TodoItem("Rapor yaz");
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

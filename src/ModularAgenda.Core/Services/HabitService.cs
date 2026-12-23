using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Repositories;

namespace ModularAgenda.Core.Services;

public record HabitStats(int CurrentStreak, int LongestStreak, bool DoneToday);

/// <summary>Alışkanlık (Zincir) sayfasının servisi.</summary>
public class HabitService : CrudService<Habit>
{
    private readonly LinkedItemsCleaner _linkedItems;

    public HabitService(IRepository<Habit> habits, LinkedItemsCleaner linkedItems) : base(habits)
    {
        ArgumentNullException.ThrowIfNull(linkedItems);
        _linkedItems = linkedItems;
    }

    /// <summary>
    /// Alışkanlığı siler; ona bağlı hatırlatıcıları da siler. Alışkanlığa not bağlanamadığı
    /// için (Habit INoteable değil) not silme çağrısı burada derlenmez bile.
    /// </summary>
    public override async Task DeleteAsync(Habit habit)
    {
        await base.DeleteAsync(habit);
        await _linkedItems.DeleteRemindersOfAsync(habit);
    }

    public async Task MarkDoneAsync(Habit habit, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(habit);
        habit.MarkDone(day);
        await UpdateAsync(habit);
    }

    public async Task UnmarkAsync(Habit habit, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(habit);
        habit.Unmark(day);
        await UpdateAsync(habit);
    }

    public HabitStats GetStats(Habit habit, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(habit);
        return new HabitStats(
            habit.GetCurrentStreak(today),
            habit.GetLongestStreak(),
            habit.IsDoneOn(today));
    }
}
using ModularAgenda.Core.Abstractions;
using ModularAgenda.Core.Exceptions;

namespace ModularAgenda.Core.Domain;

public class Habit : AgendaItem, IRemindable
{
    private readonly List<DateOnly> _completedDays = [];

    // EF Core için parametresiz private constructor
    private Habit()
    {
        Name = string.Empty;
    }

    public Habit(string name)
    {
        Name = ValidateName(name);
    }

    public string Name { get; private set; }

    public IReadOnlyCollection<DateOnly> CompletedDays => _completedDays.AsReadOnly();

    public override string Summary => Name;

    public void Rename(string name)
    {
        Name = ValidateName(name);
        MarkUpdated();
    }

    public void MarkDone(DateOnly day)
    {
        if (_completedDays.Contains(day))
            throw new HabitAlreadyMarkedException(day);

        _completedDays.Add(day);
        MarkUpdated();
    }

    public void Unmark(DateOnly day)
    {
        if (_completedDays.Remove(day))
            MarkUpdated();
    }

    public bool IsDoneOn(DateOnly day) => _completedDays.Contains(day);

    public int GetCurrentStreak(DateOnly today)
    {
        var days = _completedDays.ToHashSet();
        DateOnly cursor;

        if (days.Contains(today))
            cursor = today;
        else if (days.Contains(today.AddDays(-1)))
            cursor = today.AddDays(-1);
        else
            return 0;

        int streak = 0;
        while (days.Contains(cursor))
        {
            streak++;
            cursor = cursor.AddDays(-1);
        }

        return streak;
    }

    public int GetLongestStreak()
    {
        if (_completedDays.Count == 0)
            return 0;

        var sortedDays = _completedDays.Distinct().OrderBy(d => d).ToList();
        int longest = 1;
        int current = 1;

        for (int i = 1; i < sortedDays.Count; i++)
        {
            if (sortedDays[i] == sortedDays[i - 1].AddDays(1))
            {
                current++;
                if (current > longest)
                    longest = current;
            }
            else
            {
                current = 1;
            }
        }

        return longest;
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Alışkanlık adı boş olamaz.", nameof(name));

        return name.Trim();
    }
}
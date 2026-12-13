using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Exceptions;

namespace ModularAgenda.Tests.Domain;

public class ReminderTests
{
    // Yerel saatle kurulur; testler bilgisayarın saat diliminden etkilenmez.
    private static DateTime LocalToUtc(int day, int hour, int minute = 0) =>
        new DateTime(2026, 12, day, hour, minute, 0, DateTimeKind.Local).ToUniversalTime();

    [Fact]
    public void OneTime_Constructor_SetsTargetTimeAndSummary()
    {
        var todo = new TodoItem { Title = "Rapor yaz" };

        var reminder = new OneTimeReminder(todo, LocalToUtc(3, 14));

        Assert.Equal(todo.Id, reminder.TargetId);
        Assert.Equal(LocalToUtc(3, 14), reminder.TimeUtc);
        Assert.Equal("3 Aralık 14:00", reminder.Summary);
    }

    [Fact]
    public void OneTime_ForHabit_ThrowsHabitReminderMustBeDailyException()
    {
        Assert.Throws<HabitReminderMustBeDailyException>(
            () => new OneTimeReminder(new Habit { Name = "Kitap oku" }, LocalToUtc(3, 14)));
    }

    [Fact]
    public void OneTime_WithNonUtcTime_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new OneTimeReminder(new TodoItem(), new DateTime(2026, 12, 3, 14, 0, 0, DateTimeKind.Local)));
    }

    [Fact]
    public void OneTime_GetNextTriggerTime_ReturnsTimeOnlyBeforeItTriggers()
    {
        DateTime time = LocalToUtc(3, 14);
        var reminder = new OneTimeReminder(new CalendarEvent(), time);

        Assert.Equal(time, reminder.GetNextTriggerTime(time.AddMinutes(-1)));
        Assert.Null(reminder.GetNextTriggerTime(time));
    }

    [Fact]
    public void Daily_Constructor_SetsTargetTimeAndSummary()
    {
        var habit = new Habit { Name = "Kitap oku" };

        var reminder = new DailyReminder(habit, new TimeOnly(21, 0));

        Assert.Equal(habit.Id, reminder.TargetId);
        Assert.Equal(new TimeOnly(21, 0), reminder.Time);
        Assert.Equal("Her gün 21:00", reminder.Summary);
    }

    [Fact]
    public void Daily_GetNextTriggerTime_ReturnsTodayThenTomorrowInLocalTime()
    {
        var reminder = new DailyReminder(new Habit(), new TimeOnly(21, 0));

        Assert.Equal(LocalToUtc(3, 21), reminder.GetNextTriggerTime(LocalToUtc(3, 20, 59)));
        Assert.Equal(LocalToUtc(4, 21), reminder.GetNextTriggerTime(LocalToUtc(3, 21)));
    }
}

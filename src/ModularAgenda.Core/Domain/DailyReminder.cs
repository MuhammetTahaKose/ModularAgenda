using System.Globalization;

namespace ModularAgenda.Core.Domain;

public class DailyReminder : Reminder
{
    public DailyReminder(Habit target, TimeOnly time) : base(target.Id)
    {
        Time = time;
    }

    public TimeOnly Time { get; private set; }

    // EF Core için
    private DailyReminder() { }

    public override string Summary => $"Her gün {Time.ToString("HH:mm", CultureInfo.InvariantCulture)}";

    public override DateTime? GetNextTriggerTime(DateTime nowUtc)
    {
        DateOnly today = DateOnly.FromDateTime(nowUtc.ToLocalTime());
        DateTime next = ToUtc(today);
        return next > nowUtc ? next : ToUtc(today.AddDays(1));
    }

    private DateTime ToUtc(DateOnly localDate)
    {
        return localDate.ToDateTime(Time, DateTimeKind.Local).ToUniversalTime();
    }
}

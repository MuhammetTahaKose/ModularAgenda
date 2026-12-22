using System.Globalization;
using ModularAgenda.Core.Abstractions;
using ModularAgenda.Core.Exceptions;

namespace ModularAgenda.Core.Domain;

public class OneTimeReminder : Reminder
{
    public OneTimeReminder(IRemindable target, DateTime timeUtc) : base(target.Id)
    {
        if (target is Habit)
            throw new HabitReminderMustBeDailyException();
        if (timeUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Zaman UTC olmalıdır.", nameof(timeUtc));
        TimeUtc = timeUtc;
    }

    public DateTime TimeUtc { get; private set; }

    // EF Core için
    private OneTimeReminder() { }

    public override string Summary =>
        TimeUtc.ToLocalTime().ToString("d MMMM HH:mm", CultureInfo.GetCultureInfo("tr-TR"));

    public override DateTime? GetNextTriggerTime(DateTime nowUtc)
    {
        return TimeUtc > nowUtc ? TimeUtc : null;
    }
}

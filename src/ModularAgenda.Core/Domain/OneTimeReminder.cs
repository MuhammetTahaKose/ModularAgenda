using System.Globalization;
using ModularAgenda.Core.Abstractions;
using ModularAgenda.Core.Exceptions;

namespace ModularAgenda.Core.Domain;

public class OneTimeReminder : Reminder
{
    // TODO(Kadir): Reminder'ın tek constructor'ı targetId istediği için derleme açısından zorunlu.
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

    // TODO(Kadir):
    public override string Summary =>
        TimeUtc.ToLocalTime().ToString("d MMMM HH:mm", CultureInfo.GetCultureInfo("tr-TR"));

    // TODO(Kadir):
    public override DateTime? GetNextTriggerTime(DateTime nowUtc)
    {
        return TimeUtc > nowUtc ? TimeUtc : null;
    }
}

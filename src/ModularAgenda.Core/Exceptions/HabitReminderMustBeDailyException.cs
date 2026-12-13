namespace ModularAgenda.Core.Exceptions;

public class HabitReminderMustBeDailyException : DomainException
{
    public HabitReminderMustBeDailyException()
        : base("Alışkanlığa yalnızca günlük hatırlatıcı eklenebilir.")
    {
    }
}

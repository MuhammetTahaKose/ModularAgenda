namespace ModularAgenda.Core.Exceptions;

public class HabitAlreadyMarkedException : DomainException
{
    public HabitAlreadyMarkedException(DateOnly day)
        : base($"Alışkanlık {day:dd.MM.yyyy} günü için zaten tamamlandı olarak işaretlenmiş.")
    {
    }
}
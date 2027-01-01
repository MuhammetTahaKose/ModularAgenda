namespace ModularAgenda.Core.Exceptions;

public class TodoAlreadyCompletedException : DomainException
{
    public TodoAlreadyCompletedException()
        : base("Görev zaten tamamlanmış.")
    {
    }
}

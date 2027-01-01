namespace ModularAgenda.Core.Exceptions;

public class InvalidEventTimeException : DomainException
{
    public InvalidEventTimeException()
        : base("Bitiş saati başlangıç saatinden sonra olmalıdır.")
    {
    }
}

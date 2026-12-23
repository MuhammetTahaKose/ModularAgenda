namespace ModularAgenda.Core.Exceptions;

public class EmptyTitleException : DomainException
{
    public EmptyTitleException()
        : base("Başlık boş olamaz.")
    {
    }
}

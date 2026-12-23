namespace ModularAgenda.Core.Exceptions;

public class SubTaskNotFoundException : DomainException
{
    public SubTaskNotFoundException()
        : base("Alt görev bulunamadı.")
    {
    }
}

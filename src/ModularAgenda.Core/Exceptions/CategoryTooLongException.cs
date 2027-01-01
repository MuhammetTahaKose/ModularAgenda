namespace ModularAgenda.Core.Exceptions;

public class CategoryTooLongException : DomainException
{
    public CategoryTooLongException(int maxLength)
        : base($"Kategori en fazla {maxLength} karakter olabilir.")
    {
    }
}

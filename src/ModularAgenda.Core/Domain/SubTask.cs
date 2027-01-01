namespace ModularAgenda.Core.Domain;

/// <summary>
/// Görevin alt görevi. AgendaItem değildir: tek başına var olamaz, göreve aittir ve
/// görevle birlikte silinir (composition). Sadece TodoItem oluşturup değiştirebilir;
/// bu yüzden constructor ve metotları internal.
/// </summary>
public class SubTask
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public bool IsCompleted { get; private set; }

    internal SubTask(string title)
    {
        Id = Guid.NewGuid();
        Title = title;
    }

    // EF Core için
    private SubTask() { Title = string.Empty; }

    internal void Complete() => IsCompleted = true;

    internal void Reopen() => IsCompleted = false;
}

using ModularAgenda.Core.Domain;

namespace ModularAgenda.Core.Services.Strategies;

/// <summary>Yalnızca tamamlanmamış görevleri gösterir.</summary>
public class PendingFilterStrategy : ITodoFilterStrategy
{
    public string DisplayName => "Bekleyenler";

    public bool Matches(TodoItem todo) => !todo.IsCompleted;
}

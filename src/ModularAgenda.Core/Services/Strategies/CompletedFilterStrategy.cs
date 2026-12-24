using ModularAgenda.Core.Domain;

namespace ModularAgenda.Core.Services.Strategies;

/// <summary>Yalnızca tamamlanmış görevleri gösterir.</summary>
public class CompletedFilterStrategy : ITodoFilterStrategy
{
    public string DisplayName => "Tamamlananlar";

    public bool Matches(TodoItem todo) => todo.IsCompleted;
}

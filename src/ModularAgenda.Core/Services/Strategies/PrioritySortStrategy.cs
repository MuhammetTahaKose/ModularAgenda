using ModularAgenda.Core.Domain;

namespace ModularAgenda.Core.Services.Strategies;

/// <summary>Önceliği yüksek olan görev önce gelir; öncelikler eşitse son tarihe bakılır.</summary>
public class PrioritySortStrategy : ITodoSortStrategy
{
    public string DisplayName => "Önceliğe göre";

    public IEnumerable<TodoItem> Sort(IEnumerable<TodoItem> todos) =>
        todos
            .OrderByDescending(todo => todo.Priority)
            .ThenBy(todo => todo.DueDate ?? DateOnly.MaxValue);
}

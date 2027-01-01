using ModularAgenda.Core.Domain;

namespace ModularAgenda.Core.Services.Strategies;

/// <summary>Son tarihi yakın olan görev önce gelir; tarihi olmayanlar en sondadır.</summary>
public class DueDateSortStrategy : ITodoSortStrategy
{
    public string DisplayName => "Son tarihe göre";

    public IEnumerable<TodoItem> Sort(IEnumerable<TodoItem> todos) =>
        todos.OrderBy(todo => todo.DueDate ?? DateOnly.MaxValue);
}

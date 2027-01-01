using ModularAgenda.Core.Domain;

namespace ModularAgenda.Core.Services.Strategies;

/// <summary>Bekleyen görevler önce, tamamlananlar sonra gelir; her grup son tarihe göre sıralanır.</summary>
public class StatusSortStrategy : ITodoSortStrategy
{
    public string DisplayName => "Duruma göre";

    // false, true'dan önce sıralanır; bu yüzden tamamlanmamış görevler başa gelir.
    public IEnumerable<TodoItem> Sort(IEnumerable<TodoItem> todos) =>
        todos
            .OrderBy(todo => todo.IsCompleted)
            .ThenBy(todo => todo.DueDate ?? DateOnly.MaxValue);
}

using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Repositories;
using ModularAgenda.Core.Services.Strategies;

namespace ModularAgenda.Core.Services;

/// <summary>To-do sayfasının kullandığı servis.</summary>
public class TodoService : CrudService<TodoItem>
{
    private readonly LinkedItemsCleaner _linkedItems;

    public TodoService(ITodoRepository todos, LinkedItemsCleaner linkedItems) : base(todos)
    {
        ArgumentNullException.ThrowIfNull(linkedItems);
        _linkedItems = linkedItems;
    }

    /// <summary>Görevi siler; ona bağlı notları ve hatırlatıcıları da siler (K2.6).</summary>
    public override async Task DeleteAsync(TodoItem todo)
    {
        await base.DeleteAsync(todo);
        await _linkedItems.DeleteNotesOfAsync(todo);
        await _linkedItems.DeleteRemindersOfAsync(todo);
    }

    /// <summary>
    /// Strategy deseninin kullanıldığı yer. Hangi filtre ve sıralamanın kullanılacağına
    /// ekran karar verir; servis yalnızca verilen stratejileri uygular. Yeni bir sıralama
    /// eklemek için bu metodu değiştirmek gerekmez, yeni bir strateji sınıfı yazmak yeter.
    /// </summary>
    public async Task<IReadOnlyList<TodoItem>> GetTodosAsync(ITodoFilterStrategy filter, ITodoSortStrategy sort)
    {
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(sort);

        IReadOnlyList<TodoItem> all = await Repository.GetAllAsync();
        IEnumerable<TodoItem> filtered = all.Where(todo => filter.Matches(todo));
        return sort.Sort(filtered).ToList();
    }

    /// <summary>Görevi tamamlar. "İki kez tamamlanamaz" kuralı TodoItem'ın içindedir; servis çağırıp kaydeder.</summary>
    public async Task CompleteAsync(TodoItem todo)
    {
        ArgumentNullException.ThrowIfNull(todo);
        todo.Complete();
        await UpdateAsync(todo);
    }

    /// <summary>Tamamlanmış görevi yeniden bekleyen hâline getirir.</summary>
    public async Task ReopenAsync(TodoItem todo)
    {
        ArgumentNullException.ThrowIfNull(todo);
        todo.Reopen();
        await UpdateAsync(todo);
    }

    /// <summary>Göreve alt görev ekler ve ekleneni döndürür; ekran yeni satırı bununla gösterir.</summary>
    public async Task<SubTask> AddSubTaskAsync(TodoItem todo, string title)
    {
        ArgumentNullException.ThrowIfNull(todo);
        SubTask subTask = todo.AddSubTask(title);
        await UpdateAsync(todo);
        return subTask;
    }

    /// <summary>Alt görevi görevden çıkarır.</summary>
    public async Task RemoveSubTaskAsync(TodoItem todo, Guid subTaskId)
    {
        ArgumentNullException.ThrowIfNull(todo);
        todo.RemoveSubTask(subTaskId);
        await UpdateAsync(todo);
    }

    /// <summary>Alt görevin kutusu işaretlenince (true) tamamlar, işaret kaldırılınca (false) yeniden açar.</summary>
    public async Task SetSubTaskCompletedAsync(TodoItem todo, Guid subTaskId, bool completed)
    {
        ArgumentNullException.ThrowIfNull(todo);
        if (completed)
            todo.CompleteSubTask(subTaskId);
        else
            todo.ReopenSubTask(subTaskId);
        await UpdateAsync(todo);
    }
}

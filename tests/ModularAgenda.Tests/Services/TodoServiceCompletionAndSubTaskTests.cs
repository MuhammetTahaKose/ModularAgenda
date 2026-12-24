using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Exceptions;
using ModularAgenda.Core.Services;
using ModularAgenda.Tests.Fakes;

namespace ModularAgenda.Tests.Services;

/// <summary>
/// TodoService'in görevi tamamlama ve alt görev metotları. Kurallar TodoItem'ın içindedir;
/// burada servisin doğru metodu çağırdığı ve değişikliği kaydettiği test edilir.
/// </summary>
public class TodoServiceCompletionAndSubTaskTests
{
    private readonly FakeTodoRepository _todos = new();
    private readonly TodoService _service;

    public TodoServiceCompletionAndSubTaskTests()
    {
        _service = new TodoService(_todos, new LinkedItemsCleaner(new FakeNoteRepository(), new FakeReminderRepository()));
    }

    private async Task<TodoItem> AddTodoAsync()
    {
        var todo = new TodoItem("Rapor yaz");
        await _service.AddAsync(todo);
        return todo;
    }

    [Fact]
    public async Task CompleteAsync_WhenPending_CompletesAndSaves()
    {
        // Arrange
        TodoItem todo = await AddTodoAsync();

        // Act
        await _service.CompleteAsync(todo);

        // Assert
        Assert.True(todo.IsCompleted);
        Assert.Contains(todo.Id, _todos.UpdatedIds);
    }

    [Fact]
    public async Task CompleteAsync_WhenAlreadyCompleted_ThrowsAndDoesNotSave()
    {
        // Arrange
        TodoItem todo = await AddTodoAsync();
        todo.Complete();

        // Act + Assert
        await Assert.ThrowsAsync<TodoAlreadyCompletedException>(() => _service.CompleteAsync(todo));
        Assert.Empty(_todos.UpdatedIds);
    }

    [Fact]
    public async Task ReopenAsync_WhenCompleted_MakesItPendingAndSaves()
    {
        // Arrange
        TodoItem todo = await AddTodoAsync();
        todo.Complete();

        // Act
        await _service.ReopenAsync(todo);

        // Assert
        Assert.False(todo.IsCompleted);
        Assert.Contains(todo.Id, _todos.UpdatedIds);
    }

    [Fact]
    public async Task AddSubTaskAsync_WithTitle_AddsSavesAndReturnsTheSubTask()
    {
        // Arrange
        TodoItem todo = await AddTodoAsync();

        // Act
        SubTask created = await _service.AddSubTaskAsync(todo, "Kaynakları topla");

        // Assert
        SubTask saved = Assert.Single(todo.SubTasks);
        Assert.Equal("Kaynakları topla", saved.Title);
        Assert.Equal(saved.Id, created.Id);
        Assert.Contains(todo.Id, _todos.UpdatedIds);
    }

    [Fact]
    public async Task AddSubTaskAsync_WhenTitleIsEmpty_ThrowsAndDoesNotSave()
    {
        // Arrange
        TodoItem todo = await AddTodoAsync();

        // Act + Assert
        await Assert.ThrowsAsync<EmptyTitleException>(() => _service.AddSubTaskAsync(todo, ""));
        Assert.Empty(todo.SubTasks);
        Assert.Empty(_todos.UpdatedIds);
    }

    [Fact]
    public async Task RemoveSubTaskAsync_WhenSubTaskExists_RemovesOnlyThatOneAndSaves()
    {
        // Arrange
        TodoItem todo = await AddTodoAsync();
        SubTask removed = todo.AddSubTask("Silinecek");
        SubTask kept = todo.AddSubTask("Kalacak");

        // Act
        await _service.RemoveSubTaskAsync(todo, removed.Id);

        // Assert
        Assert.Equal(kept.Id, Assert.Single(todo.SubTasks).Id);
        Assert.Contains(todo.Id, _todos.UpdatedIds);
    }

    [Fact]
    public async Task RemoveSubTaskAsync_WhenSubTaskIsMissing_ThrowsAndDoesNotSave()
    {
        // Arrange
        TodoItem todo = await AddTodoAsync();

        // Act + Assert
        await Assert.ThrowsAsync<SubTaskNotFoundException>(() => _service.RemoveSubTaskAsync(todo, Guid.NewGuid()));
        Assert.Empty(_todos.UpdatedIds);
    }

    [Fact]
    public async Task SetSubTaskCompletedAsync_WithTrueThenFalse_CompletesThenReopensAndSavesEachTime()
    {
        // Arrange
        TodoItem todo = await AddTodoAsync();
        SubTask subTask = todo.AddSubTask("Kaynakları topla");

        // Act + Assert: işaretle
        await _service.SetSubTaskCompletedAsync(todo, subTask.Id, completed: true);
        Assert.True(todo.SubTasks.Single().IsCompleted);
        Assert.Single(_todos.UpdatedIds);

        // Act + Assert: işareti kaldır
        await _service.SetSubTaskCompletedAsync(todo, subTask.Id, completed: false);
        Assert.False(todo.SubTasks.Single().IsCompleted);
        Assert.Equal(2, _todos.UpdatedIds.Count);
    }
}

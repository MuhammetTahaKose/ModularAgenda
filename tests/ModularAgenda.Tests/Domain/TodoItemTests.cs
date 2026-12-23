using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Exceptions;

namespace ModularAgenda.Tests.Domain;

public class TodoItemTests
{
    private static readonly DateOnly Today = new(2026, 12, 22);

    // DateTime.UtcNow'un iki çağrı arasında kesin ilerlemesi için kısa bekleme.
    private static void WaitForClockToAdvance() => Thread.Sleep(15);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WhenTitleIsEmpty_ThrowsEmptyTitleException(string title)
    {
        Assert.Throws<EmptyTitleException>(() => new TodoItem(title));
    }

    [Fact]
    public void Rename_WhenTitleIsEmpty_ThrowsAndKeepsOldTitle()
    {
        // Arrange
        var todo = new TodoItem("Rapor yaz");

        // Act & Assert
        Assert.Throws<EmptyTitleException>(() => todo.Rename(" "));
        Assert.Equal("Rapor yaz", todo.Title);
    }

    [Fact]
    public void Complete_WhenCalled_SetsCompletedAndAdvancesUpdatedAt()
    {
        // Arrange
        var todo = new TodoItem("Rapor yaz");
        DateTime updatedBefore = todo.UpdatedAtUtc;
        WaitForClockToAdvance();

        // Act
        todo.Complete();

        // Assert
        Assert.True(todo.IsCompleted);
        Assert.True(todo.UpdatedAtUtc > updatedBefore);
    }

    [Fact]
    public void Complete_WhenAlreadyCompleted_ThrowsTodoAlreadyCompletedException()
    {
        // Arrange
        var todo = new TodoItem("Rapor yaz");
        todo.Complete();

        // Act & Assert
        Assert.Throws<TodoAlreadyCompletedException>(() => todo.Complete());
    }

    [Fact]
    public void Complete_AfterReopen_Succeeds()
    {
        // Arrange
        var todo = new TodoItem("Rapor yaz");
        todo.Complete();
        todo.Reopen();

        // Act
        todo.Complete();

        // Assert
        Assert.True(todo.IsCompleted);
    }

    [Fact]
    public void IsOverdue_WhenPastDueAndNotCompleted_ReturnsTrue()
    {
        var todo = new TodoItem("Rapor yaz", dueDate: Today.AddDays(-1));

        Assert.True(todo.IsOverdue(Today));
    }

    [Fact]
    public void IsOverdue_WhenPastDueButCompleted_ReturnsFalse()
    {
        var todo = new TodoItem("Rapor yaz", dueDate: Today.AddDays(-1));
        todo.Complete();

        Assert.False(todo.IsOverdue(Today));
    }

    [Fact]
    public void IsOverdue_WhenThereIsNoDueDate_ReturnsFalse()
    {
        var todo = new TodoItem("Rapor yaz");

        Assert.False(todo.IsOverdue(Today));
    }

    [Fact]
    public void IsOverdue_WhenDueToday_ReturnsFalse()
    {
        var todo = new TodoItem("Rapor yaz", dueDate: Today);

        Assert.False(todo.IsOverdue(Today));
    }

    [Fact]
    public void AddSubTask_WhenTitleIsEmpty_ThrowsEmptyTitleException()
    {
        var todo = new TodoItem("Rapor yaz");

        Assert.Throws<EmptyTitleException>(() => todo.AddSubTask(" "));
        Assert.Empty(todo.SubTasks);
    }

    [Fact]
    public void SubTask_AddCompleteAndRemove_ChangesTheList()
    {
        // Arrange
        var todo = new TodoItem("Rapor yaz");
        SubTask sources = todo.AddSubTask("Kaynakları topla");
        SubTask draft = todo.AddSubTask("Taslağı yaz");

        // Act
        todo.CompleteSubTask(sources.Id);
        todo.RemoveSubTask(draft.Id);

        // Assert
        SubTask remaining = Assert.Single(todo.SubTasks);
        Assert.Equal("Kaynakları topla", remaining.Title);
        Assert.True(remaining.IsCompleted);
    }

    [Fact]
    public void ReopenSubTask_AfterComplete_MarksItNotCompleted()
    {
        // Arrange
        var todo = new TodoItem("Rapor yaz");
        SubTask subTask = todo.AddSubTask("Kaynakları topla");
        todo.CompleteSubTask(subTask.Id);

        // Act
        todo.ReopenSubTask(subTask.Id);

        // Assert
        Assert.False(subTask.IsCompleted);
    }

    [Fact]
    public void SubTaskMethods_WithUnknownId_ThrowSubTaskNotFoundException()
    {
        // Arrange
        var todo = new TodoItem("Rapor yaz");
        todo.AddSubTask("Kaynakları topla");
        Guid unknownId = Guid.NewGuid();

        // Act & Assert
        Assert.Throws<SubTaskNotFoundException>(() => todo.RemoveSubTask(unknownId));
        Assert.Throws<SubTaskNotFoundException>(() => todo.CompleteSubTask(unknownId));
        Assert.Throws<SubTaskNotFoundException>(() => todo.ReopenSubTask(unknownId));
    }
}

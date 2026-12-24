using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Services.Strategies;

namespace ModularAgenda.Tests.Services.Strategies;

/// <summary>Görev sıralama stratejileri.</summary>
public class TodoSortStrategyTests
{
    private static DateOnly Dec(int day) => new(2026, 12, day);

    [Fact]
    public void DueDateSort_WhenDatesDiffer_PutsNearestDateFirst()
    {
        // Arrange
        var later = new TodoItem("20 Aralık", dueDate: Dec(20));
        var sooner = new TodoItem("10 Aralık", dueDate: Dec(10));

        // Act
        IEnumerable<TodoItem> result = new DueDateSortStrategy().Sort([later, sooner]);

        // Assert
        Assert.Equal(new[] { "10 Aralık", "20 Aralık" }, result.Select(todo => todo.Title));
    }

    [Fact]
    public void DueDateSort_WhenTodoHasNoDueDate_PutsItLast()
    {
        // Arrange
        var undated = new TodoItem("Tarihsiz");
        var dated = new TodoItem("20 Aralık", dueDate: Dec(20));

        // Act
        IEnumerable<TodoItem> result = new DueDateSortStrategy().Sort([undated, dated]);

        // Assert
        Assert.Equal(new[] { "20 Aralık", "Tarihsiz" }, result.Select(todo => todo.Title));
    }

    [Fact]
    public void PrioritySort_WhenPrioritiesDiffer_PutsHighFirst()
    {
        // Arrange: tarihler bilerek ters; öncelik tarihten önce gelmeli
        var low = new TodoItem("Düşük", Priority.Low, Dec(1));
        var medium = new TodoItem("Orta", Priority.Medium, Dec(10));
        var high = new TodoItem("Yüksek", Priority.High, Dec(20));

        // Act
        IEnumerable<TodoItem> result = new PrioritySortStrategy().Sort([medium, low, high]);

        // Assert
        Assert.Equal(new[] { "Yüksek", "Orta", "Düşük" }, result.Select(todo => todo.Title));
    }

    [Fact]
    public void PrioritySort_WhenPrioritiesAreEqual_SortsByDueDateWithUndatedLast()
    {
        // Arrange
        var undated = new TodoItem("Tarihsiz", Priority.High);
        var later = new TodoItem("20 Aralık", Priority.High, Dec(20));
        var sooner = new TodoItem("10 Aralık", Priority.High, Dec(10));

        // Act
        IEnumerable<TodoItem> result = new PrioritySortStrategy().Sort([undated, later, sooner]);

        // Assert
        Assert.Equal(new[] { "10 Aralık", "20 Aralık", "Tarihsiz" }, result.Select(todo => todo.Title));
    }

    [Fact]
    public void StatusSort_WhenSomeAreCompleted_PutsPendingFirst()
    {
        // Arrange: tamamlananın tarihi bilerek daha yakın; durum tarihten önce gelmeli
        var completed = new TodoItem("Tamamlandı", dueDate: Dec(1));
        completed.Complete();
        var pending = new TodoItem("Bekliyor", dueDate: Dec(20));

        // Act
        IEnumerable<TodoItem> result = new StatusSortStrategy().Sort([completed, pending]);

        // Assert
        Assert.Equal(new[] { "Bekliyor", "Tamamlandı" }, result.Select(todo => todo.Title));
    }

    [Fact]
    public void StatusSort_WhenStatusIsEqual_SortsByDueDateWithUndatedLast()
    {
        // Arrange
        var undated = new TodoItem("Tarihsiz");
        var later = new TodoItem("20 Aralık", dueDate: Dec(20));
        var sooner = new TodoItem("10 Aralık", dueDate: Dec(10));

        // Act
        IEnumerable<TodoItem> result = new StatusSortStrategy().Sort([undated, later, sooner]);

        // Assert
        Assert.Equal(new[] { "10 Aralık", "20 Aralık", "Tarihsiz" }, result.Select(todo => todo.Title));
    }
}

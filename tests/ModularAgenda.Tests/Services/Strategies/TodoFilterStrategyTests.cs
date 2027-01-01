using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Services.Strategies;

namespace ModularAgenda.Tests.Services.Strategies;

/// <summary>Görev filtreleme stratejileri.</summary>
public class TodoFilterStrategyTests
{
    private static DateOnly Dec(int day) => new(2026, 12, day);

    private static TodoItem CompletedTodo(DateOnly? dueDate = null)
    {
        var todo = new TodoItem("Tamamlandı", dueDate: dueDate);
        todo.Complete();
        return todo;
    }

    [Fact]
    public void AllFilter_ForPendingAndCompletedTodos_MatchesBoth()
    {
        var filter = new AllFilterStrategy();

        Assert.True(filter.Matches(new TodoItem("Bekliyor")));
        Assert.True(filter.Matches(CompletedTodo()));
    }

    [Fact]
    public void PendingFilter_ForPendingAndCompletedTodos_MatchesOnlyPending()
    {
        var filter = new PendingFilterStrategy();

        Assert.True(filter.Matches(new TodoItem("Bekliyor")));
        Assert.False(filter.Matches(CompletedTodo()));
    }

    [Fact]
    public void CompletedFilter_ForPendingAndCompletedTodos_MatchesOnlyCompleted()
    {
        var filter = new CompletedFilterStrategy();

        Assert.False(filter.Matches(new TodoItem("Bekliyor")));
        Assert.True(filter.Matches(CompletedTodo()));
    }

    [Theory]
    [InlineData(22, true)]  // dün bitmeliydi
    [InlineData(23, false)] // son günü bugün, henüz gecikmedi
    [InlineData(24, false)] // yarın
    public void OverdueFilter_WhenTodayIsDec23_MatchesOnlyEarlierDueDates(int dueDay, bool expected)
    {
        var filter = new OverdueFilterStrategy(() => Dec(23));

        Assert.Equal(expected, filter.Matches(new TodoItem("Rapor yaz", dueDate: Dec(dueDay))));
    }

    [Fact]
    public void OverdueFilter_ForCompletedOrUndatedTodos_DoesNotMatch()
    {
        var filter = new OverdueFilterStrategy(() => Dec(23));

        Assert.False(filter.Matches(CompletedTodo(dueDate: Dec(1))));
        Assert.False(filter.Matches(new TodoItem("Tarihsiz")));
    }

    [Fact]
    public void OverdueFilter_WhenDayChanges_UsesTheNewDate()
    {
        // Arrange: uygulama gece yarısı açık kalırsa filtre dünün tarihinde takılmamalı
        DateOnly today = Dec(23);
        var filter = new OverdueFilterStrategy(() => today);
        var dueToday = new TodoItem("Son günü 23 Aralık", dueDate: Dec(23));
        Assert.False(filter.Matches(dueToday));

        // Act
        today = Dec(24);

        // Assert
        Assert.True(filter.Matches(dueToday));
    }

    [Fact]
    public void OverdueFilter_WhenNoDateIsGiven_UsesTheComputersDate()
    {
        var filter = new OverdueFilterStrategy();
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        Assert.True(filter.Matches(new TodoItem("Dün", dueDate: today.AddDays(-1))));
        Assert.False(filter.Matches(new TodoItem("Yarın", dueDate: today.AddDays(1))));
    }
}

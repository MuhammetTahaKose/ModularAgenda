using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Exceptions;

namespace ModularAgenda.Tests.Domain;

public class HabitTests
{
    [Fact]
    public void Constructor_WhenNameIsEmpty_ThrowsException()
    {
        Assert.Throws<EmptyTitleException>(() => new Habit("   "));
    }

    [Fact]
    public void Rename_WhenNameIsEmpty_ThrowsAndKeepsOldName()
    {
        // Arrange
        var habit = new Habit("Kitap oku");

        // Act & Assert
        Assert.Throws<EmptyTitleException>(() => habit.Rename(" "));
        Assert.Equal("Kitap oku", habit.Name);
    }

    [Fact]
    public void MarkDone_WhenCalledTwiceForSameDay_ThrowsHabitAlreadyMarkedException()
    {
        // Arrange
        var habit = new Habit("Kitap oku");
        var day = new DateOnly(2026, 12, 22);
        habit.MarkDone(day);

        // Act & Assert
        Assert.Throws<HabitAlreadyMarkedException>(() => habit.MarkDone(day));
    }

    [Fact]
    public void MarkDone_AfterUnmark_Succeeds()
    {
        // Arrange
        var habit = new Habit("Su iç");
        var day = new DateOnly(2026, 12, 22);
        habit.MarkDone(day);
        habit.Unmark(day);

        // Act
        habit.MarkDone(day);

        // Assert
        Assert.True(habit.IsDoneOn(day));
    }

    [Fact]
    public void GetCurrentStreak_WhenNeverDone_ReturnsZero()
    {
        var habit = new Habit("Koşu");
        var today = new DateOnly(2026, 12, 22);

        Assert.Equal(0, habit.GetCurrentStreak(today));
    }

    [Fact]
    public void GetCurrentStreak_WhenDoneTodayAndYesterday_ReturnsTwo()
    {
        var habit = new Habit("Koşu");
        var today = new DateOnly(2026, 12, 22);
        habit.MarkDone(today.AddDays(-1));
        habit.MarkDone(today);

        Assert.Equal(2, habit.GetCurrentStreak(today));
    }

    [Fact]
    public void GetCurrentStreak_WhenDoneOnlyYesterday_ReturnsOne()
    {
        var habit = new Habit("Koşu");
        var today = new DateOnly(2026, 12, 22);
        habit.MarkDone(today.AddDays(-1));

        Assert.Equal(1, habit.GetCurrentStreak(today));
    }

    [Fact]
    public void GetCurrentStreak_WhenThereIsAGap_BreaksStreak()
    {
        var habit = new Habit("Koşu");
        var today = new DateOnly(2026, 12, 22);
        habit.MarkDone(today.AddDays(-3));
        habit.MarkDone(today.AddDays(-1));

        Assert.Equal(1, habit.GetCurrentStreak(today));
    }

    [Fact]
    public void GetLongestStreak_WithMultipleStreaks_ReturnsLongest()
    {
        var habit = new Habit("Meditasyon");
        var start = new DateOnly(2026, 12, 1);

        // 3 günlük seri
        habit.MarkDone(start);
        habit.MarkDone(start.AddDays(1));
        habit.MarkDone(start.AddDays(2));

        // 1 günlük boşluk sonrası 2 günlük seri
        habit.MarkDone(start.AddDays(4));
        habit.MarkDone(start.AddDays(5));

        Assert.Equal(3, habit.GetLongestStreak());
    }
}
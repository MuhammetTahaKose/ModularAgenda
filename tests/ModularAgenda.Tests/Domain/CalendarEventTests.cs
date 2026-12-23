using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Exceptions;

namespace ModularAgenda.Tests.Domain;

public class CalendarEventTests
{
    private static readonly DateOnly Day = new(2026, 12, 23);
    private static readonly TimeOnly Nine = new(9, 0);
    private static readonly TimeOnly Ten = new(10, 0);

    // DateTime.UtcNow'un iki çağrı arasında kesin ilerlemesi için kısa bekleme.
    private static void WaitForClockToAdvance() => Thread.Sleep(15);

    [Fact]
    public void Constructor_WhenTitleIsEmpty_ThrowsEmptyTitleException()
    {
        Assert.Throws<EmptyTitleException>(() => new CalendarEvent(" ", Day, Nine, Ten));
    }

    [Theory]
    [InlineData(10, 0, 9, 0)]   // bitiş başlangıçtan önce
    [InlineData(10, 0, 10, 0)]  // bitiş başlangıçla aynı
    public void Constructor_WhenEndIsNotAfterStart_ThrowsInvalidEventTimeException(
        int startHour, int startMinute, int endHour, int endMinute)
    {
        Assert.Throws<InvalidEventTimeException>(() => new CalendarEvent(
            "Toplantı", Day, new TimeOnly(startHour, startMinute), new TimeOnly(endHour, endMinute)));
    }

    [Fact]
    public void Constructor_WithCategory31Characters_ThrowsCategoryTooLongException()
    {
        Assert.Throws<CategoryTooLongException>(
            () => new CalendarEvent("Toplantı", Day, Nine, Ten, new string('a', 31)));
    }

    [Fact]
    public void Constructor_WithCategory30Characters_Succeeds()
    {
        var meeting = new CalendarEvent("Toplantı", Day, Nine, Ten, new string('a', 30));

        Assert.Equal(new string('a', 30), meeting.Category);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyCategory_KeepsCategoryNull(string? category)
    {
        var meeting = new CalendarEvent("Toplantı", Day, Nine, Ten, category);

        Assert.Null(meeting.Category);
    }

    [Fact]
    public void Constructor_WithoutColor_UsesBlue()
    {
        var meeting = new CalendarEvent("Toplantı", Day, Nine, Ten);

        Assert.Equal(EventColor.Blue, meeting.Color);
    }

    [Fact]
    public void CalendarDate_ReturnsDate()
    {
        var meeting = new CalendarEvent("Toplantı", Day, Nine, Ten);

        Assert.Equal(Day, meeting.CalendarDate);
    }

    [Fact]
    public void Reschedule_WithValidTimes_ChangesDateAndTimesAndAdvancesUpdatedAt()
    {
        // Arrange
        var meeting = new CalendarEvent("Toplantı", Day, Nine, Ten);
        DateTime updatedBefore = meeting.UpdatedAtUtc;
        WaitForClockToAdvance();

        // Act
        meeting.Reschedule(Day.AddDays(1), new TimeOnly(14, 0), new TimeOnly(15, 30));

        // Assert
        Assert.Equal(Day.AddDays(1), meeting.Date);
        Assert.Equal(new TimeOnly(14, 0), meeting.StartTime);
        Assert.Equal(new TimeOnly(15, 30), meeting.EndTime);
        Assert.True(meeting.UpdatedAtUtc > updatedBefore);
    }

    [Fact]
    public void Reschedule_WhenEndIsNotAfterStart_ThrowsAndKeepsOldSchedule()
    {
        // Arrange
        var meeting = new CalendarEvent("Toplantı", Day, Nine, Ten);

        // Act & Assert
        Assert.Throws<InvalidEventTimeException>(
            () => meeting.Reschedule(Day.AddDays(1), new TimeOnly(15, 0), new TimeOnly(14, 0)));
        Assert.Equal(Day, meeting.Date);
        Assert.Equal(Nine, meeting.StartTime);
        Assert.Equal(Ten, meeting.EndTime);
    }

    [Fact]
    public void SetCategory_WhenTooLong_ThrowsAndKeepsOldCategory()
    {
        // Arrange
        var meeting = new CalendarEvent("Toplantı", Day, Nine, Ten, "Okul");

        // Act & Assert
        Assert.Throws<CategoryTooLongException>(() => meeting.SetCategory(new string('a', 31)));
        Assert.Equal("Okul", meeting.Category);
    }

    [Fact]
    public void Rename_WhenTitleIsEmpty_ThrowsAndKeepsOldTitle()
    {
        // Arrange
        var meeting = new CalendarEvent("Toplantı", Day, Nine, Ten);

        // Act & Assert
        Assert.Throws<EmptyTitleException>(() => meeting.Rename(""));
        Assert.Equal("Toplantı", meeting.Title);
    }
}

using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Exceptions;

namespace ModularAgenda.Tests.Domain;

public class LinkedNoteTests
{
    [Fact]
    public void Constructor_WithTarget_IsLinkedAndHasNoCalendarDate()
    {
        var todo = new TodoItem("Rapor yaz");

        var note = new Note(todo, "Kısa not");

        Assert.Equal(todo.Id, note.TargetId);
        Assert.Null(note.CalendarDate);
    }

    [Fact]
    public void Constructor_WithDate_HasNoTarget()
    {
        Assert.Null(new Note(new DateOnly(2026, 12, 3), "Annemi ara").TargetId);
    }

    [Fact]
    public void Constructor_WithTargetAndEmptyText_ThrowsEmptyNoteTextException()
    {
        var meeting = new CalendarEvent("Toplantı", new DateOnly(2026, 12, 3), new TimeOnly(9, 0), new TimeOnly(10, 0));

        Assert.Throws<EmptyNoteTextException>(() => new Note(meeting, " "));
    }
}

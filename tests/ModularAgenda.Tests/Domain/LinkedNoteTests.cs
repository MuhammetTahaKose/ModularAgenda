using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Exceptions;

namespace ModularAgenda.Tests.Domain;

public class LinkedNoteTests
{
    [Fact]
    public void Constructor_WithTarget_IsLinkedAndHasNoCalendarDate()
    {
        var todo = new TodoItem { Title = "Rapor yaz" };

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
        Assert.Throws<EmptyNoteTextException>(() => new Note(new CalendarEvent(), " "));
    }
}

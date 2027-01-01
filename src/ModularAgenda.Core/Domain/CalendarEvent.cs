using ModularAgenda.Core.Abstractions;
using ModularAgenda.Core.Exceptions;

namespace ModularAgenda.Core.Domain;

/// <summary>Tek günlük etkinlik: bir tarih, başlangıç ve bitiş saati.</summary>
public class CalendarEvent : AgendaItem, ICalendarItem, INoteable, IRemindable
{
    private const int CategoryMaxLength = 30;

    public CalendarEvent(string title, DateOnly date, TimeOnly startTime, TimeOnly endTime,
                         string? category = null, EventColor color = EventColor.Blue)
    {
        Title = ValidateTitle(title);
        EnsureEndIsAfterStart(startTime, endTime);
        Date = date;
        StartTime = startTime;
        EndTime = endTime;
        Category = ValidateCategory(category);
        Color = ValidateColor(color);
    }

    // EF Core için
    private CalendarEvent() { Title = string.Empty; }

    public string Title { get; private set; }
    public DateOnly Date { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }
    public string? Category { get; private set; }
    public EventColor Color { get; private set; }

    public DateOnly? CalendarDate => Date;

    public override string Summary => Title;

    public void Rename(string title)
    {
        Title = ValidateTitle(title);
        MarkUpdated();
    }

    public void Reschedule(DateOnly date, TimeOnly startTime, TimeOnly endTime)
    {
        EnsureEndIsAfterStart(startTime, endTime);
        Date = date;
        StartTime = startTime;
        EndTime = endTime;
        MarkUpdated();
    }

    public void SetCategory(string? category)
    {
        Category = ValidateCategory(category);
        MarkUpdated();
    }

    public void SetColor(EventColor color)
    {
        Color = ValidateColor(color);
        MarkUpdated();
    }

    private static string ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new EmptyTitleException();

        return title.Trim();
    }

    private static void EnsureEndIsAfterStart(TimeOnly startTime, TimeOnly endTime)
    {
        if (endTime <= startTime)
            throw new InvalidEventTimeException();
    }

    // Kategori isteğe bağlıdır: boş bırakılırsa null olarak tutulur.
    private static string? ValidateCategory(string? category)
    {
        if (string.IsNullOrWhiteSpace(category))
            return null;

        string trimmed = category.Trim();
        if (trimmed.Length > CategoryMaxLength)
            throw new CategoryTooLongException(CategoryMaxLength);

        return trimmed;
    }

    // Tanımsız bir enum değeri kullanıcı değil programcı hatasıdır.
    private static EventColor ValidateColor(EventColor color)
    {
        if (!Enum.IsDefined(color))
            throw new ArgumentOutOfRangeException(nameof(color));

        return color;
    }
}

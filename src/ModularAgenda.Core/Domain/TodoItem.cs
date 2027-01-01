using ModularAgenda.Core.Abstractions;
using ModularAgenda.Core.Exceptions;

namespace ModularAgenda.Core.Domain;

public class TodoItem : AgendaItem, ICalendarItem, INoteable, IRemindable
{
    private readonly List<SubTask> _subTasks = [];

    public TodoItem(string title, Priority priority = Priority.Medium, DateOnly? dueDate = null)
    {
        Title = ValidateTitle(title);
        Priority = ValidatePriority(priority);
        DueDate = dueDate;
    }

    // EF Core için
    private TodoItem() { Title = string.Empty; }

    public string Title { get; private set; }
    public Priority Priority { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public bool IsCompleted { get; private set; }
    public IReadOnlyList<SubTask> SubTasks => _subTasks.AsReadOnly();

    // Takvimde son tarihinde görünür; son tarihi yoksa takvimde görünmez.
    public DateOnly? CalendarDate => DueDate;

    public override string Summary => Title;

    public void Rename(string title)
    {
        Title = ValidateTitle(title);
        MarkUpdated();
    }

    public void ChangePriority(Priority priority)
    {
        Priority = ValidatePriority(priority);
        MarkUpdated();
    }

    public void SetDueDate(DateOnly? dueDate)
    {
        DueDate = dueDate;
        MarkUpdated();
    }

    public void Complete()
    {
        if (IsCompleted)
            throw new TodoAlreadyCompletedException();

        IsCompleted = true;
        MarkUpdated();
    }

    public void Reopen()
    {
        if (!IsCompleted) return;

        IsCompleted = false;
        MarkUpdated();
    }

    // Tamamlanmamış ve son tarihi bugünden önce olan görev gecikmiştir.
    public bool IsOverdue(DateOnly today) =>
        !IsCompleted && DueDate is DateOnly dueDate && dueDate < today;

    public SubTask AddSubTask(string title)
    {
        var subTask = new SubTask(ValidateTitle(title));
        _subTasks.Add(subTask);
        MarkUpdated();
        return subTask;
    }

    public void RemoveSubTask(Guid subTaskId)
    {
        _subTasks.Remove(FindSubTask(subTaskId));
        MarkUpdated();
    }

    public void CompleteSubTask(Guid subTaskId)
    {
        FindSubTask(subTaskId).Complete();
        MarkUpdated();
    }

    public void ReopenSubTask(Guid subTaskId)
    {
        FindSubTask(subTaskId).Reopen();
        MarkUpdated();
    }

    private SubTask FindSubTask(Guid subTaskId) =>
        _subTasks.FirstOrDefault(s => s.Id == subTaskId) ?? throw new SubTaskNotFoundException();

    private static string ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new EmptyTitleException();

        return title.Trim();
    }

    // Tanımsız bir enum değeri (örn. (Priority)7) kullanıcı değil programcı hatasıdır.
    private static Priority ValidatePriority(Priority priority)
    {
        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority));

        return priority;
    }
}

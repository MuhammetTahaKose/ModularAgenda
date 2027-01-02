using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ModularAgenda.App.Helpers;
using ModularAgenda.Core.Abstractions;
using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Exceptions;
using ModularAgenda.Core.Services;

namespace ModularAgenda.App;

public sealed class LinkedNotesViewModel : INotifyPropertyChanged
{
    private readonly NoteService _noteService;
    private readonly INoteable _target;
    private readonly DateOnly _targetDate;
    private string _newNoteText = string.Empty;
    private string? _errorMessage;

    public LinkedNotesViewModel(NoteService noteService, INoteable target, DateOnly? targetDate = null)
    {
        _noteService = noteService;
        _target = target;
        _targetDate = targetDate ?? DateOnly.FromDateTime(DateTime.Today);

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        AddNoteCommand = new AsyncRelayCommand(AddNoteAsync);
        DeleteNoteCommand = new RelayCommand<Note>(note => _ = DeleteNoteAsync(note));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Note> Notes { get; } = [];

    public string TargetTitle => _target switch
    {
        TodoItem todo => todo.Title,
        Habit habit => habit.Name,
        _ => _target.ToString() ?? "Hedef"
    };

    public string NewNoteText
    {
        get => _newNoteText;
        set => SetProperty(ref _newNoteText, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public ICommand LoadCommand { get; }
    public ICommand AddNoteCommand { get; }
    public ICommand DeleteNoteCommand { get; }

    public async Task LoadAsync()
    {
        ErrorMessage = null;
        try
        {
            var items = await _noteService.GetForTargetAsync(_target);
            Notes.Clear();
            foreach (var item in items)
                Notes.Add(item);
        }
        catch (DomainException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch
        {
            ErrorMessage = "Beklenmeyen bir hata oluştu";
        }
    }

    private async Task AddNoteAsync()
    {
        if (string.IsNullOrWhiteSpace(NewNoteText))
        {
            ErrorMessage = "Not metni boş olamaz.";
            return;
        }

        ErrorMessage = null;
        try
        {
            var note = new Note(_target, NewNoteText.Trim());
            await _noteService.AddAsync(note);
            NewNoteText = string.Empty;
            await LoadAsync();
        }
        catch (DomainException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch
        {
            ErrorMessage = "Beklenmeyen bir hata oluştu";
        }
    }

    private async Task DeleteNoteAsync(Note? note)
    {
        if (note is null || !ConfirmationDialog.ConfirmDelete())
            return;

        ErrorMessage = null;
        try
        {
            await _noteService.DeleteAsync(note);
            await LoadAsync();
        }
        catch (DomainException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch
        {
            ErrorMessage = "Beklenmeyen bir hata oluştu";
        }
    }

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private sealed class RelayCommand<T>(Action<T?> execute, Func<T?, bool>? canExecute = null) : ICommand
         where T : class
    {
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter) => canExecute?.Invoke(parameter as T) ?? true;

        public void Execute(object? parameter) => execute(parameter as T);
    }
}

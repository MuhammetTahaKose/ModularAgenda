using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ModularAgenda.App.Helpers;
using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Exceptions;
using ModularAgenda.Core.Services;

namespace ModularAgenda.App;

public sealed class HabitsViewModel : INotifyPropertyChanged
{
    private readonly HabitService _habitService;
    private string? _errorMessage;
    private string _newHabitTitle = string.Empty;
    private Habit? _selectedHabit;

    public HabitsViewModel(HabitService habitService)
    {
        _habitService = habitService;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        AddCommand = new AsyncRelayCommand(AddAsync);
        ToggleTodayCommand = new AsyncRelayCommand(ToggleTodayAsync);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Habit> Habits { get; } = [];

    public Habit? SelectedHabit
    {
        get => _selectedHabit;
        set => SetProperty(ref _selectedHabit, value);
    }

    public string NewHabitTitle
    {
        get => _newHabitTitle;
        set => SetProperty(ref _newHabitTitle, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public ICommand LoadCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand ToggleTodayCommand { get; }

    public async Task LoadAsync()
    {
        ErrorMessage = null;
        try
        {
            var items = await _habitService.GetAllAsync();
            Habits.Clear();
            foreach (var item in items)
                Habits.Add(item);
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

    private async Task AddAsync()
    {
        if (string.IsNullOrWhiteSpace(NewHabitTitle))
            return;

        ErrorMessage = null;
        try
        {
            var habit = new Habit(NewHabitTitle.Trim());

            await _habitService.AddAsync(habit);
            NewHabitTitle = string.Empty;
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

    private async Task ToggleTodayAsync()
    {
        if (SelectedHabit is null)
            return;

        ErrorMessage = null;
        try
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (SelectedHabit.IsDoneOn(today))
                await _habitService.UnmarkAsync(SelectedHabit, today);
            else
                await _habitService.MarkDoneAsync(SelectedHabit, today);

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

    public bool ConfirmDelete() => ConfirmationDialog.ConfirmDelete();

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
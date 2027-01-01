using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ModularAgenda.App.Helpers;
using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Exceptions;
using ModularAgenda.Core.Services;
using ModularAgenda.Core.Services.Strategies;

namespace ModularAgenda.App;

public sealed class TodosViewModel : INotifyPropertyChanged
{
    private readonly TodoService _todoService;
    private string? _errorMessage;
    private string _newTodoTitle = string.Empty;
    private ITodoSortStrategy _selectedSort = TodoStrategies.SortOptions[0];
    private ITodoFilterStrategy _selectedFilter = TodoStrategies.FilterOptions[0];
    private TodoItem? _selectedTodo;

    public TodosViewModel(
        TodoService todoService,
        ITodoFilterStrategy? defaultFilter = null,
        ITodoSortStrategy? defaultSort = null)
    {
        _todoService = todoService;
        if (defaultFilter is not null)
            _selectedFilter = defaultFilter;
        if (defaultSort is not null)
            _selectedSort = defaultSort;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        AddCommand = new AsyncRelayCommand(AddAsync);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<TodoItem> Todos { get; } = [];

    public IReadOnlyList<ITodoSortStrategy> SortOptions => TodoStrategies.SortOptions;

    public IReadOnlyList<ITodoFilterStrategy> FilterOptions => TodoStrategies.FilterOptions;

    public TodoItem? SelectedTodo
    {
        get => _selectedTodo;
        set => SetProperty(ref _selectedTodo, value);
    }

    public ITodoSortStrategy SelectedSort
    {
        get => _selectedSort;
        set
        {
            SetProperty(ref _selectedSort, value);
            _ = LoadAsync();
        }
    }

    public ITodoFilterStrategy SelectedFilter
    {
        get => _selectedFilter;
        set
        {
            SetProperty(ref _selectedFilter, value);
            _ = LoadAsync();
        }
    }

    public string NewTodoTitle
    {
        get => _newTodoTitle;
        set => SetProperty(ref _newTodoTitle, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public ICommand LoadCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }

    public async Task LoadAsync()
    {
        ErrorMessage = null;
        try
        {
            var items = await _todoService.GetTodosAsync(SelectedFilter, SelectedSort);

            Todos.Clear();
            foreach (var item in items)
                Todos.Add(item);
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
        if (string.IsNullOrWhiteSpace(NewTodoTitle))
            return;

        ErrorMessage = null;
        try
        {
            var item = new TodoItem(NewTodoTitle.Trim(), Priority.Medium, null);
            await _todoService.AddAsync(item);
            NewTodoTitle = string.Empty;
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

    private async Task DeleteAsync()
    {
        if (SelectedTodo is null || !ConfirmDelete())
            return;

        ErrorMessage = null;
        try
        {
            await _todoService.DeleteAsync(SelectedTodo);
            SelectedTodo = null;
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
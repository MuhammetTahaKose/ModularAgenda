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
    private readonly ITodoFilterStrategy? _filterStrategy;
    private readonly ITodoSortStrategy? _sortStrategy;
    private string? _errorMessage;
    private string _newTodoTitle = string.Empty;
    private string _selectedSort = "Son tarihe göre";
    private string _selectedFilter = "Tümü";
    private TodoItem? _selectedTodo;

    public TodosViewModel(
        TodoService todoService,
        ITodoFilterStrategy? defaultFilter = null,
        ITodoSortStrategy? defaultSort = null)
    {
        _todoService = todoService;
        _filterStrategy = defaultFilter;
        _sortStrategy = defaultSort;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        AddCommand = new AsyncRelayCommand(AddAsync);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<TodoItem> Todos { get; } = [];

    public IReadOnlyList<string> SortOptions { get; } =
        ["Son tarihe göre", "Önceliğe göre", "Duruma göre"];

    public IReadOnlyList<string> FilterOptions { get; } =
        ["Tümü", "Bekleyenler", "Tamamlananlar", "Gecikmiş"];

    public TodoItem? SelectedTodo
    {
        get => _selectedTodo;
        set => SetProperty(ref _selectedTodo, value);
    }

    public string SelectedSort
    {
        get => _selectedSort;
        set
        {
            SetProperty(ref _selectedSort, value);
            _ = LoadAsync();
        }
    }

    public string SelectedFilter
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
            IReadOnlyList<TodoItem> items = (_filterStrategy is not null && _sortStrategy is not null)
                ? await _todoService.GetTodosAsync(_filterStrategy, _sortStrategy)
                : await _todoService.GetAllAsync();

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
            var item = new TodoItem
            {
                Title = NewTodoTitle.Trim()
            };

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
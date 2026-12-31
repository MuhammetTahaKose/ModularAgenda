using System.Windows;
using ModularAgenda.Core.Abstractions;
using ModularAgenda.Core.Domain;
using ModularAgenda.Core.Services;

namespace ModularAgenda.App;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly NoteService _noteService;
    private CancellationTokenSource? _linkedNotesLoadCts;

    public MainWindow(
        MonthViewModel viewModel,
        TodoService todoService,
        HabitService habitService,
        NoteService noteService)
    {
        InitializeComponent();
        _noteService = noteService;
        DataContext = viewModel;

        var todosVm = new TodosViewModel(todoService);
        var habitsVm = new HabitsViewModel(habitService);

        TodosViewControl.DataContext = todosVm;
        HabitsViewControl.DataContext = habitsVm;

        todosVm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(TodosViewModel.SelectedTodo))
                _ = UpdateLinkedNotesTargetAsync(todosVm.SelectedTodo);
        };

        habitsVm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(HabitsViewModel.SelectedHabit))
                _ = UpdateLinkedNotesTargetAsync(habitsVm.SelectedHabit);
        };
    }

    private async Task UpdateLinkedNotesTargetAsync(object? selectedItem)
    {
        if (selectedItem is not INoteable target)
            return;

        _linkedNotesLoadCts?.Cancel();
        _linkedNotesLoadCts?.Dispose();
        var cts = new CancellationTokenSource();
        _linkedNotesLoadCts = cts;

        var vm = new LinkedNotesViewModel(_noteService, target, null);
        LinkedNotesViewControl.DataContext = vm;

        try
        {
            await vm.LoadAsync();
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            // Yeni hedef seçildiği için önceki yükleme iptal edildi.
        }
    }
}
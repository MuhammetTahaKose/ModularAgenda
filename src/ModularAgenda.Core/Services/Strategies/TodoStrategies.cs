namespace ModularAgenda.Core.Services.Strategies;

/// <summary>
/// Görev ekranındaki iki seçim kutusunun (ComboBox) seçenekleri. Yeni bir strateji
/// yazılınca ekranda görünmesi için buraya eklenmesi yeterlidir.
/// </summary>
public static class TodoStrategies
{
    public static IReadOnlyList<ITodoSortStrategy> SortOptions { get; } =
    [
        new DueDateSortStrategy(),
        new PrioritySortStrategy(),
        new StatusSortStrategy()
    ];

    public static IReadOnlyList<ITodoFilterStrategy> FilterOptions { get; } =
    [
        new AllFilterStrategy(),
        new PendingFilterStrategy(),
        new CompletedFilterStrategy(),
        new OverdueFilterStrategy()
    ];
}

using ModularAgenda.Core.Services.Strategies;

namespace ModularAgenda.Tests.Services.Strategies;

/// <summary>Ekrandaki seçim kutularının listeleri: unutulan ya da adı karışan seçenek kalmasın.</summary>
public class TodoStrategiesTests
{
    [Fact]
    public void SortOptions_ForSelectionBox_ListsEverySortByName()
    {
        Assert.Equal(
            new[] { "Son tarihe göre", "Önceliğe göre", "Duruma göre" },
            TodoStrategies.SortOptions.Select(option => option.DisplayName));
    }

    [Fact]
    public void FilterOptions_ForSelectionBox_ListsEveryFilterByName()
    {
        Assert.Equal(
            new[] { "Tümü", "Bekleyenler", "Tamamlananlar", "Gecikmiş" },
            TodoStrategies.FilterOptions.Select(option => option.DisplayName));
    }
}

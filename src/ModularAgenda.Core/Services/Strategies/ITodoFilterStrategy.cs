using ModularAgenda.Core.Domain;

namespace ModularAgenda.Core.Services.Strategies;

/// <summary>
/// Strategy deseni: görev listesini süzmenin bir yolu (tümü, bekleyenler, tamamlananlar,
/// gecikmiş). Ekran hangisini kullanacağını seçer ve TodoService.GetTodosAsync'e verir.
/// Seçenekler TodoStrategies.FilterOptions listesindedir.
/// </summary>
public interface ITodoFilterStrategy
{
    /// <summary>Ekrandaki seçim kutusunda (ComboBox) görünecek ad.</summary>
    string DisplayName { get; }

    /// <summary>Görev listede gösterilsin mi?</summary>
    bool Matches(TodoItem todo);
}

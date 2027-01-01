using ModularAgenda.Core.Domain;

namespace ModularAgenda.Core.Services.Strategies;

/// <summary>Son tarihi geçmiş ve hâlâ tamamlanmamış görevleri gösterir.</summary>
public class OverdueFilterStrategy : ITodoFilterStrategy
{
    private readonly Func<DateOnly> _today;

    /// <param name="today">
    /// Bugünün tarihini veren fonksiyon; verilmezse bilgisayarın tarihi kullanılır. Hazır bir
    /// tarih yerine fonksiyon alınır, çünkü uygulama gece yarısı açık kalırsa gün değişir.
    /// </param>
    public OverdueFilterStrategy(Func<DateOnly>? today = null)
    {
        _today = today ?? (() => DateOnly.FromDateTime(DateTime.Today));
    }

    public string DisplayName => "Gecikmiş";

    public bool Matches(TodoItem todo) => todo.IsOverdue(_today());
}

using ModularAgenda.Core.Domain;

namespace ModularAgenda.Core.Services.Strategies;

/// <summary>Hiçbir görevi elemez; bütün görevler görünür.</summary>
public class AllFilterStrategy : ITodoFilterStrategy
{
    public string DisplayName => "Tümü";

    public bool Matches(TodoItem todo) => true;
}

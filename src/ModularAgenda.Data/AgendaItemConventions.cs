using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ModularAgenda.Core.Domain;

namespace ModularAgenda.Data;

/// <summary>AgendaItem'dan türeyen bütün tablolar için ortak veritabanı kuralları.</summary>
internal static class AgendaItemConventions
{
    // SQLite tarihin UTC olduğunu saklamaz; okunan DateTime'ın Kind değeri Unspecified gelir.
    // Bu dönüştürücü okurken değeri yeniden UTC olarak işaretler.
    private static readonly ValueConverter<DateTime, DateTime> UtcConverter = new(
        value => value,
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

    public static void ApplyAgendaItemConventions(this ModelBuilder modelBuilder)
    {
        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(AgendaItem).IsAssignableFrom(entityType.ClrType)) continue;

            foreach (IMutableProperty property in entityType.GetDeclaredProperties())
            {
                // Id'yi veritabanı değil, AgendaItem constructor'ı üretir.
                if (property.Name == nameof(AgendaItem.Id))
                    property.ValueGenerated = ValueGenerated.Never;

                // Adı "Utc" ile biten alanlar UTC'dir; yerel saat tutan alanlara dokunulmaz.
                bool isDateTime = property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?);
                if (isDateTime && property.Name.EndsWith("Utc", StringComparison.Ordinal))
                    property.SetValueConverter(UtcConverter);
            }
        }
    }
}

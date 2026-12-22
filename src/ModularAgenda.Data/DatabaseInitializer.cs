using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;

namespace ModularAgenda.Data;

/// <summary>Uygulama açılırken veritabanını oluşturur ya da son sürüme yükseltir.</summary>
public static class DatabaseInitializer
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        await MarkEnsureCreatedDatabaseAsync(context);
        await context.Database.MigrateAsync();
    }

    /// <summary>
    /// İlk prototip veritabanını EnsureCreated ile oluşturuyordu: tablolar var ama migration
    /// geçmişi yok. O tablolar InitialCreate ile aynı olduğu için bu migration "uygulandı"
    /// olarak işaretlenir; yoksa Migrate aynı tabloları yeniden oluşturmaya çalışıp hata verirdi.
    /// Kayıtlı notlar korunur.
    /// </summary>
    private static async Task MarkEnsureCreatedDatabaseAsync(AppDbContext context)
    {
        var creator = context.GetService<IRelationalDatabaseCreator>();
        var history = context.GetService<IHistoryRepository>();

        if (!await creator.ExistsAsync() || !await creator.HasTablesAsync() || await history.ExistsAsync())
            return;

        string initialCreate = context.Database.GetMigrations().First();

        // İkisi birlikte yapılır: yarıda kalırsa boş bir geçmiş tablosu kalmasın.
        await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync();
        await context.Database.ExecuteSqlRawAsync(history.GetCreateScript());
        await context.Database.ExecuteSqlRawAsync(
            history.GetInsertScript(new HistoryRow(initialCreate, ProductInfo.GetVersion())));
        await transaction.CommitAsync();
    }
}

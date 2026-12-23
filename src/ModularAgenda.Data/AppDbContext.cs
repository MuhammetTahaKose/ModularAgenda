using Microsoft.EntityFrameworkCore;
using ModularAgenda.Core.Domain;

namespace ModularAgenda.Data;

public class AppDbContext : DbContext
{
    public AppDbContext() { }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Note> Notes => Set<Note>();
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();
    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();
    public DbSet<Habit> Habits => Set<Habit>();
    public DbSet<Reminder> Reminders => Set<Reminder>();
    public DbSet<OneTimeReminder> OneTimeReminders => Set<OneTimeReminder>();
    public DbSet<DailyReminder> DailyReminders => Set<DailyReminder>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=agenda.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global Query Filter: Soft Delete
        modelBuilder.Entity<Note>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<TodoItem>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<CalendarEvent>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Habit>().HasQueryFilter(e => !e.IsDeleted);
        // OneTimeReminder ve DailyReminder aynı tabloda (TPH); EF Core filtreyi sadece kök tipe kabul eder.
        modelBuilder.Entity<Reminder>().HasQueryFilter(e => !e.IsDeleted);

        // Repository'lerin tarih aralığı ve bağlı kayıt sorguları için index'ler
        modelBuilder.Entity<Note>().HasIndex(e => e.Date);
        modelBuilder.Entity<Note>().HasIndex(e => e.TargetId);
        modelBuilder.Entity<TodoItem>().HasIndex(e => e.DueDate);
        modelBuilder.Entity<CalendarEvent>().HasIndex(e => e.Date);
        modelBuilder.Entity<Reminder>().HasIndex(e => e.TargetId);
        modelBuilder.Entity<Habit>()
            .PrimitiveCollection(h => h.CompletedDays)
            .HasField("_completedDays");

        modelBuilder.Entity<CalendarEvent>().Property(e => e.Category).HasMaxLength(30);

        // Alt görevler göreve aittir (composition): ayrı SubTasks tablosunda durur, görev
        // tablodan silinirse onlar da silinir (cascade). Tablonun anahtarı SubTask.Id değil,
        // veritabanının ürettiği gizli bir RowId'dir. SubTask.Id constructor'da dolduğu için
        // anahtar olsaydı EF Core, UpdateAsync'te yeni eklenen alt görevi "var olan kayıt"
        // sanar ve INSERT yerine UPDATE denerdi.
        modelBuilder.Entity<TodoItem>().OwnsMany(t => t.SubTasks, subTask =>
        {
            subTask.ToTable("SubTasks");
            subTask.WithOwner().HasForeignKey("TodoItemId");
            subTask.Property<int>("RowId");
            subTask.HasKey("RowId");
            subTask.HasIndex(s => s.Id).IsUnique();
        });
        modelBuilder.Entity<TodoItem>()
            .Navigation(t => t.SubTasks)
            .HasField("_subTasks");
        modelBuilder.ApplyAgendaItemConventions();
    }
}


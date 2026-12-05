using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using WoodworkingWorkshop.Entities;

namespace WoodworkingWorkshop.Data
{
    public class DataContext : DbContext
    {
        public DbSet<Material> Materials { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<MaterialUsage> MaterialUsages { get; set; }
        public DbSet<MaterialUsageItem> MaterialUsageItems { get; set; }

        private readonly ILogger<DataContext> _logger;

        // Конструктор с логгером (для DI)
        public DataContext(ILogger<DataContext> logger = null)
        {
            _logger = logger;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=(localdb)\\mssqllocaldb;Database=WoodworkingWorkshopDB;" +
                    "Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MaterialUsageItem>()
                .HasOne(m => m.MaterialUsage)
                .WithMany(mu => mu.MaterialUsageItems)
                .HasForeignKey(m => m.MaterialUsageId);

            modelBuilder.Entity<MaterialUsageItem>()
                .HasOne(m => m.Material)
                .WithMany()
                .HasForeignKey(m => m.MaterialId);
        }

        // ===== ЛОГИРОВАНИЕ ИЗМЕНЕНИЙ =====
        public override int SaveChanges()
        {
            LogChanges();
            return base.SaveChanges();
        }

        public override System.Threading.Tasks.Task<int> SaveChangesAsync(
            System.Threading.CancellationToken cancellationToken = default)
        {
            LogChanges();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void LogChanges()
        {
            if (_logger == null) return;

            foreach (EntityEntry entry in ChangeTracker.Entries())
            {
                // Пропускаем MaterialUsageItem — он логируется вместе с MaterialUsage
                if (entry.Entity is MaterialUsageItem) continue;

                string entityName = entry.Entity.GetType().Name;
                string message = null;

                switch (entry.State)
                {
                    case EntityState.Added:
                        message = $" ДОБАВЛЕНА запись в {entityName}: {GetEntityInfo(entry)}";
                        break;

                    case EntityState.Modified:
                        message = $"" +
                            $"" +
                            $" ИЗМЕНЕНА запись в {entityName}: {GetEntityInfo(entry)}";
                        LogModifiedProperties(entry, entityName);
                        break;

                    case EntityState.Deleted:
                        message = $" УДАЛЕНА запись из {entityName}: {GetEntityInfo(entry)}";
                        break;
                }

                if (message != null)
                    _logger.LogInformation(message);
            }
        }

        private string GetEntityInfo(EntityEntry entry)
        {
            // Пытаемся получить Id для идентификации записи
            var idProp = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "Id");
            return idProp != null ? $"Id = {idProp.CurrentValue}" : entry.Entity.ToString();
        }

        private void LogModifiedProperties(EntityEntry entry, string entityName)
        {
            foreach (var prop in entry.Properties)
            {
                if (prop.IsModified && prop.OriginalValue != null &&
                    !Equals(prop.OriginalValue, prop.CurrentValue))
                {
                    _logger.LogInformation(
                        $"   📝 Поле '{prop.Metadata.Name}': " +
                        $"было '{prop.OriginalValue}' → стало '{prop.CurrentValue}'");
                }
            }
        }
    }
}
using Microsoft.EntityFrameworkCore;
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

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=WoodworkingWorkshopDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка связи многие-ко-многим через MaterialUsageItem
            modelBuilder.Entity<MaterialUsageItem>()
                .HasOne(m => m.MaterialUsage)
                .WithMany(mu => mu.MaterialUsageItems)
                .HasForeignKey(m => m.MaterialUsageId);

            modelBuilder.Entity<MaterialUsageItem>()
                .HasOne(m => m.Material)
                .WithMany()
                .HasForeignKey(m => m.MaterialId);
        }
    }
}
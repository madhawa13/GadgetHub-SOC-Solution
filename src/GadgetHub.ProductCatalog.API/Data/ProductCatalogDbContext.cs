using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Models;

namespace GadgetHub.ProductCatalog.API.Data
{
    public class ProductCatalogDbContext : DbContext
    {
        public ProductCatalogDbContext(DbContextOptions<ProductCatalogDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Product configuration
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Brand).IsRequired().HasMaxLength(50);
                entity.Property(e => e.SKU).IsRequired().HasMaxLength(20);
                entity.Property(e => e.BasePrice).HasColumnType("REAL");
                entity.HasIndex(e => e.SKU).IsUnique();
                entity.HasIndex(e => new { e.Category, e.Brand });
            });

            // Seed data removed for SQLite compatibility
        }
    }
}

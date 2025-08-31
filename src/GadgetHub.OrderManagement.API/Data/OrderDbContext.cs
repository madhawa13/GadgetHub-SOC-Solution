using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Models;

namespace GadgetHub.OrderManagement.API.Data
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<DistributorOrder> DistributorOrders { get; set; }
        public DbSet<DistributorOrderItem> DistributorOrderItems { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Address> Addresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Order configuration
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TotalAmount).HasColumnType("REAL");
                entity.Property(e => e.Status).HasConversion<string>();
                entity.HasMany(e => e.Items).WithOne().HasForeignKey("OrderId");
                entity.HasMany(e => e.DistributorOrders).WithOne().HasForeignKey(d => d.OrderId);
            });

            // OrderItem configuration
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UnitPrice).HasColumnType("REAL");
                entity.Ignore(e => e.TotalPrice);
            });

            // DistributorOrder configuration
            modelBuilder.Entity<DistributorOrder>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DistributorName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.DistributorOrderId).HasMaxLength(100);
                entity.Property(e => e.Amount).HasColumnType("REAL");
                entity.Property(e => e.Status).HasConversion<string>();
                entity.HasMany(e => e.Items).WithOne().HasForeignKey("DistributorOrderId");
            });

            // DistributorOrderItem configuration
            modelBuilder.Entity<DistributorOrderItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UnitPrice).HasColumnType("REAL");
                entity.Ignore(e => e.TotalPrice);
            });

            // Customer configuration
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.HasOne(e => e.Address).WithOne().HasForeignKey<Address>("CustomerId");
                entity.Ignore(e => e.FullName);
            });

            // Address configuration
            modelBuilder.Entity<Address>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Street).IsRequired().HasMaxLength(200);
                entity.Property(e => e.City).IsRequired().HasMaxLength(100);
                entity.Property(e => e.State).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PostalCode).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Country).IsRequired().HasMaxLength(100);
            });
        }
    }
}

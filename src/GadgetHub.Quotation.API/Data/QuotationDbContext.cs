using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Models;

namespace GadgetHub.Quotation.API.Data
{
    public class QuotationDbContext : DbContext
    {
        public QuotationDbContext(DbContextOptions<QuotationDbContext> options) : base(options)
        {
        }

        public DbSet<QuotationRequest> QuotationRequests { get; set; }
        public DbSet<QuotationRequestItem> QuotationRequestItems { get; set; }
        public DbSet<DistributorQuotation> DistributorQuotations { get; set; }
        public DbSet<DistributorQuotationItem> DistributorQuotationItems { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Address> Addresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // QuotationRequest configuration
            modelBuilder.Entity<QuotationRequest>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Status).HasConversion<string>();
                entity.HasMany(e => e.Items).WithOne().HasForeignKey("QuotationRequestId");
                entity.HasMany(e => e.Quotations).WithOne().HasForeignKey(q => q.QuotationRequestId);
            });

            // QuotationRequestItem configuration
            modelBuilder.Entity<QuotationRequestItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Quantity).IsRequired();
            });

            // DistributorQuotation configuration
            modelBuilder.Entity<DistributorQuotation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DistributorName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.TotalAmount).HasColumnType("REAL");
                entity.Property(e => e.Status).HasConversion<string>();
                entity.HasMany(e => e.Items).WithOne().HasForeignKey("DistributorQuotationId");
            });

            // DistributorQuotationItem configuration
            modelBuilder.Entity<DistributorQuotationItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UnitPrice).HasColumnType("REAL");
                entity.Ignore(e => e.TotalPrice);
                entity.Ignore(e => e.IsFullyAvailable);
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

            // Seed data removed for SQLite compatibility
        }
    }
}

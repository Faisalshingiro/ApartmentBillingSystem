using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Models;

namespace ApartmentBillingSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Apartment> Apartments { get; set; }
        public DbSet<Receipt> Receipts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Tenant
            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.RoomNumber);
                entity.HasOne(t => t.Apartment)
                      .WithMany()
                      .HasForeignKey(t => t.ApartmentId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure Bill
            modelBuilder.Entity<Bill>(entity =>
            {
                entity.HasIndex(e => new { e.TenantId, e.BillingMonth }).IsUnique();
                entity.HasIndex(e => e.DueDate);
                entity.HasIndex(e => e.IsPaid);
            });

            // Configure Payment
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasIndex(e => e.PaymentDate);
                entity.HasIndex(e => e.TenantId);
            });
            
            // Configure Apartment
            modelBuilder.Entity<Apartment>(entity =>
            {
                entity.HasIndex(e => e.RoomNumber).IsUnique();
                entity.Property(e => e.RentAmount).HasColumnType("decimal(18,2)");
            });

            // Configure Receipt
            modelBuilder.Entity<Receipt>(entity =>
            {
                entity.HasIndex(e => e.ReceiptNumber).IsUnique();
                entity.HasIndex(e => e.PaymentId);
                entity.HasOne(r => r.Payment)
                      .WithMany()
                      .HasForeignKey(r => r.PaymentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}



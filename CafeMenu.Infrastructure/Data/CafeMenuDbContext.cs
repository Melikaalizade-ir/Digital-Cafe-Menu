using CafeMenu.Domain.Entities;
using CafeMenu.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CafeMenu.Infrastructure.Data;

public class CafeMenuDbContext : IdentityDbContext<ApplicationUser>
{
    public CafeMenuDbContext(
        DbContextOptions<CafeMenuDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<CafeSettings> CafeSettings { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.CustomerName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(o => o.CustomerPhone)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            entity.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.ProductName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(i => i.UnitPrice)
                .HasPrecision(18, 2);

            entity.Property(i => i.Subtotal)
                .HasPrecision(18, 2);

            entity.HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.Description)
                .HasMaxLength(500);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(p => p.Description)
                .HasMaxLength(1000);

            entity.Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FullName)
                .HasMaxLength(150);
        });
        modelBuilder.Entity<CafeSettings>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.CafeName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(s => s.LogoUrl)
                .HasMaxLength(500);

            entity.Property(s => s.PhoneNumber)
                .HasMaxLength(20);

            entity.Property(s => s.Address)
                .HasMaxLength(500);

            entity.Property(s => s.InstagramUrl)
                .HasMaxLength(300);

            entity.Property(s => s.TelegramUrl)
                .HasMaxLength(300);

            entity.Property(s => s.FooterText)
                .HasMaxLength(1000);
        });
    }
}
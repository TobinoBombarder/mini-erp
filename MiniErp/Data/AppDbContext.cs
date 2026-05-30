using Microsoft.EntityFrameworkCore;
using MiniErp.Entities;
using MiniErp.Models;

namespace MiniErp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<SalesOrder> SalesOrders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Invoice> Invoices { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Price).HasColumnType("numeric(18,2)");
            e.HasOne(p => p.Category)
             .WithMany(c => c.Products)
             .HasForeignKey(p => p.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.Property(i => i.UnitPrice).HasColumnType("numeric(18,2)");
            e.Property(i => i.TotalPrice).HasColumnType("numeric(18,2)");
            e.HasOne(i => i.SalesOrder)
             .WithMany(o => o.Items)
             .HasForeignKey(i => i.SalesOrderId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(i => i.Product)
             .WithMany(p => p.OrderItems)
             .HasForeignKey(i => i.ProductId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SalesOrder>(e =>
        {
            e.Property(o => o.TotalAmount).HasColumnType("numeric(18,2)");
            e.HasOne(o => o.Customer)
             .WithMany(c => c.SalesOrders)
             .HasForeignKey(o => o.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.Invoice)
             .WithOne(i => i.SalesOrder)
             .HasForeignKey<Invoice>(i => i.SalesOrderId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Invoice>(e =>
        {
            e.Property(i => i.TotalAmount).HasColumnType("numeric(18,2)");
            e.HasIndex(i => i.InvoiceNumber).IsUnique();
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.HasIndex(c => c.Email).IsUnique();
        });
    }
}

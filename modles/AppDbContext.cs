using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;


namespace OrderManagement.modles
{

    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.Entity<Product>()
                .Property(p => p.RowVersion).IsRowVersion();

            b.Entity<Product>()
                .HasIndex(p => p.SKU).IsUnique();

            b.Entity<Order>().HasIndex(o => o.CreatedAt);

            b.Entity<OrderItem>()
                .HasOne(i => i.Product)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            b.Entity<Customer>()
                .HasIndex(c => c.Email).IsUnique();

            b.Entity<Customer>()
                .HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

}

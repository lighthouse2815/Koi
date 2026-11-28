using Koi.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Koi.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Drink> Drinks => Set<Drink>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Category>().ToTable("Category");
        builder.Entity<Drink>().HasOne(value => value.Category).WithMany(value => value.Drinks).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Drink>().HasIndex(value => new { value.CategoryId, value.SortOrder });
        builder.Entity<Drink>().Property(value => value.Price).HasPrecision(12, 0);
        builder.Entity<OrderItem>().HasOne(value => value.Drink).WithMany().OnDelete(DeleteBehavior.SetNull);
        builder.Entity<OrderItem>().Property(value => value.UnitPrice).HasPrecision(12, 0);
        builder.Entity<Order>().HasIndex(value => value.StoreId);
        builder.Entity<Order>().HasIndex(value => new { value.Status, value.CreatedAt });
        builder.Entity<Order>().HasIndex(value => new { value.CustomerId, value.CreatedAt });
    }
}

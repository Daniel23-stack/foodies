using FoodiePlatform.RestaurantService.Models;
using FoodiePlatform.Shared.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace FoodiePlatform.RestaurantService.Data;

public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options)
        : base(options)
    {
    }

    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<RestaurantHours> RestaurantHours { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status)
                .HasConversion<int>();
            entity.HasIndex(e => e.VendorId);
            entity.HasIndex(e => new {e.Latitude, e.Longitude});
        });

        modelBuilder.Entity<RestaurantHours>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Restaurant)
                .WithMany(r => r.Hours)
                .HasForeignKey(e => e.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
        });
    }
}


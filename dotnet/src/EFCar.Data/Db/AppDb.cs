using Microsoft.EntityFrameworkCore;
using EFCar.Data.Models;

namespace EFCar.Data.Db;

public class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options) : base(options)
    {
    }

    public DbSet<VehicleMakeModel> VehicleMakes { get; set; } = null!;
    public DbSet<VehicleModelModel> VehicleModels { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<VehicleMakeModel>(entity =>
        {
            entity.ToTable("VehicleMakes");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasMany(e => e.VehicleModels)
                .WithOne(e => e.VehicleMake)
                .HasForeignKey(e => e.VehicleMakeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.Name);
        });

        modelBuilder.Entity<VehicleModelModel>(entity =>
        {
            entity.ToTable("VehicleModels");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.EngineType).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.VehicleMakeId);
        });
    }
}
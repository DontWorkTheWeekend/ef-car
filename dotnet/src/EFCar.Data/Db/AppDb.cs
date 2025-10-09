using Microsoft.EntityFrameworkCore;
using EFCar.Data.Models.Part;
using EFCar.Data.Models.Vehicle;

namespace EFCar.Data.Db;

public class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    // Part
    public required DbSet<PartModel> Parts { get; set; }

    // Vehicle
    public required DbSet<VehicleMakeModel> VehicleMakes { get; set; }

    public required DbSet<VehicleModelModel> VehicleModels { get; set; }

    public required DbSet<VehicleGenerationModel> VehicleGenerations { get; set; }

    public required DbSet<VehicleGenerationPartModel> VehicleGenerationParts { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // convert all enums to strings
        configurationBuilder
            .Properties<Enum>()
            .HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Part
        PartModel.OnModelCreating(modelBuilder);

        // Vehicle
        VehicleMakeModel.OnModelCreating(modelBuilder);
        VehicleModelModel.OnModelCreating(modelBuilder);
        VehicleGenerationModel.OnModelCreating(modelBuilder);
        VehicleGenerationPartModel.OnModelCreating(modelBuilder);
    }
}
using EFCar.Data.Models.Base;
using EFCar.Data.Models.Vehicle;
using Microsoft.EntityFrameworkCore;

namespace EFCar.Data.Models.Part;

public abstract class PartModel : BaseIdModel
{
    // columns
    public required string Name { get; set; }

    public string? Description { get; set; }

    // collection navigation properties (virtual, initialized, no setters)
    public virtual ICollection<VehicleGenerationPartModel> VehicleGenerationParts { get; } = new List<VehicleGenerationPartModel>();

    public virtual ICollection<VehicleGenerationModel> VehicleGenerations { get; } = new List<VehicleGenerationModel>();

    public static void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<PartModel>(entity =>
        {
            ConfigureBase(entity);

            // TPH
            EngineModel.OnModelCreating(modelBuilder);
            TransmissionModel.OnModelCreating(modelBuilder);
            entity.HasDiscriminator()
                .HasValue<EngineModel>("Engine")
                .HasValue<TransmissionModel>("Transmission");
        });
}

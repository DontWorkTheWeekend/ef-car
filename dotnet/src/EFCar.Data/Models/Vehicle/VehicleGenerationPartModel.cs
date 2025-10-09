using EFCar.Data.Models.Base;
using EFCar.Data.Models.Part;
using Microsoft.EntityFrameworkCore;

namespace EFCar.Data.Models.Vehicle;

public class VehicleGenerationPartModel : BaseModel
{
    // foreign keys (private setters)
    public Guid VehicleGenerationId { get; private set; }

    public Guid PartId { get; private set; }

    // reference navigation properties (virtual, nullable, public setters)
    public virtual VehicleGenerationModel? VehicleGeneration { get; set; }

    public virtual PartModel? Part { get; set; }

    public static void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<VehicleGenerationPartModel>(entity =>
        {
            ConfigureBase(entity);

            // composite primary key
            entity.HasKey(gp => new { gp.VehicleGenerationId, gp.PartId });

            // relationships
            entity.HasOne(gp => gp.VehicleGeneration)
                .WithMany(g => g.VehicleGenerationParts)
                .HasForeignKey(gp => gp.VehicleGenerationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(gp => gp.Part)
                .WithMany(p => p.VehicleGenerationParts)
                .HasForeignKey(gp => gp.PartId)
                .OnDelete(DeleteBehavior.Cascade);
        });
}

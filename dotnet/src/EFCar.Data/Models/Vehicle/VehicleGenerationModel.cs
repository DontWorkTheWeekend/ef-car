using EFCar.Data.Models.Base;
using EFCar.Data.Models.Part;
using Microsoft.EntityFrameworkCore;

namespace EFCar.Data.Models.Vehicle;

public class VehicleGenerationModel : BaseIdModel
{
    // columns
    public int GenerationNumber { get; set; }

    public int StartYear { get; set; }

    public int EndYear { get; set; }

    // foreign keys (private setters)
    public Guid VehicleModelId { get; private set; }

    // reference navigation properties (virtual, nullable, public setters)
    public virtual VehicleModelModel? VehicleModel { get; set; }

    // collection navigation properties (virtual, initialized, no setters)
    public virtual ICollection<VehicleGenerationPartModel> VehicleGenerationParts { get; } = new List<VehicleGenerationPartModel>();

    public virtual ICollection<PartModel> Parts { get; } = new List<PartModel>();

    public static void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<VehicleGenerationModel>(entity =>
        {
            ConfigureBase(entity);
            
            // indexes
            entity.HasIndex(m => m.GenerationNumber)
                .IsUnique();
            entity.HasIndex(m => m.StartYear);
            entity.HasIndex(m => m.EndYear);

            // relationships
            entity.HasOne(g => g.VehicleModel)
                .WithMany(m => m.VehicleGenerations)
                .HasForeignKey(g => g.VehicleModelId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(g => g.Parts)
                .WithMany(p => p.VehicleGenerations)
                .UsingEntity<VehicleGenerationPartModel>();
        });
}

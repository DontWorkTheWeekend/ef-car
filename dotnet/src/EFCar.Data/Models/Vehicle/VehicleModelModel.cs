using EFCar.Data.Models.Base;
using Microsoft.EntityFrameworkCore;

namespace EFCar.Data.Models.Vehicle;

public class VehicleModelModel : BaseIdModel
{
    // columns
    public required string Name { get; set; }

    // foreign keys (private setters)
    public Guid VehicleMakeId { get; private set; }
    
    // reference navigation properties (virtual, nullable, public setters)
    public virtual VehicleMakeModel? VehicleMake { get; set; }
    
    // collection navigation properties (virtual, initialized, no setters)
    public virtual ICollection<VehicleGenerationModel> VehicleGenerations { get; } = new List<VehicleGenerationModel>();

    public static void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<VehicleModelModel>(entity =>
        {
            ConfigureBase(entity);
            
            // indexes
            entity.HasIndex(m => m.Name);
            
            // relationships
            entity.HasOne(m => m.VehicleMake)
                .WithMany(m => m.VehicleModels)
                .HasForeignKey(m => m.VehicleMakeId)
                .OnDelete(DeleteBehavior.Cascade);
        });
}
using EFCar.Data.Enums;
using EFCar.Data.Models.Base;
using Microsoft.EntityFrameworkCore;

namespace EFCar.Data.Models.Vehicle;

public class VehicleMakeModel : BaseIdModel
{
    // columns
    public required string Name { get; set; }

    public Country Country { get; set; }

    // collection navigation properties (virtual, initialized, no setters)
    public virtual ICollection<VehicleModelModel> VehicleModels { get; } = new List<VehicleModelModel>();

    public static void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<VehicleMakeModel>(entity =>
        {
            ConfigureBase(entity);
            
            // indexes
            entity.HasIndex(m => m.Name);
            entity.HasIndex(m => m.Country);
        });
}
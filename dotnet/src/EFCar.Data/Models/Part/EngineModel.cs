using Microsoft.EntityFrameworkCore;

namespace EFCar.Data.Models.Part;

public class EngineModel : PartModel
{
    // columns
    public int? Cylinders { get; set; }

    public decimal? DisplacementLiters { get; set; }

    public int? Horsepower { get; set; }

    public int? TorqueFtLbs { get; set; }

    public static new void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<EngineModel>(entity =>
        {
            // TPH type - don't call ConfigureBase

            // indexes
            entity.HasIndex(m => m.Cylinders);
            entity.HasIndex(m => m.DisplacementLiters);
            entity.HasIndex(m => m.Horsepower);
            entity.HasIndex(m => m.TorqueFtLbs);
        });
}
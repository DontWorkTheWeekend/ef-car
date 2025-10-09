using EFCar.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace EFCar.Data.Models.Part;

public class TransmissionModel : PartModel
{
    // columns
    public TransmissionType? Type { get; set; }

    public int? Gears { get; set; }

    public static new void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<TransmissionModel>(entity =>
        {
            // TPH type - don't call ConfigureBase

            // indexes
            entity.HasIndex(m => m.Type);
            entity.HasIndex(m => m.Gears);
        });
}

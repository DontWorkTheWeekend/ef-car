using System.ComponentModel.DataAnnotations;

namespace EFCar.Data.Models;

public class VehicleMakeModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Country { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<VehicleModelModel> VehicleModels { get; set; } = new List<VehicleModelModel>();
}
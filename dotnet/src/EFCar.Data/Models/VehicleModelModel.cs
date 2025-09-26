using System.ComponentModel.DataAnnotations;

namespace EFCar.Data.Models;

public class VehicleModelModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Type { get; set; }

    public int? Year { get; set; }

    [MaxLength(50)]
    public string? EngineType { get; set; }

    public int VehicleMakeId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual VehicleMakeModel VehicleMake { get; set; } = null!;
}
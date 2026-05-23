using System.ComponentModel.DataAnnotations;

namespace ZooAPI.Models.DTOs;

public class CreateFarmParcelDto
{
    [Required]
    public int FarmId { get; set; }

    [Required]
    public int ParcelId { get; set; }

    [Required]
    [MaxLength(100)]
    public string CropType { get; set; } = string.Empty;
}

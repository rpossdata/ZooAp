namespace ZooAPI.Models.DTOs;

public class FarmParcelResponseDto
{
    public int Id { get; set; }
    public int FarmId { get; set; }
    public int ParcelId { get; set; }
    public string CropType { get; set; } = string.Empty;
}

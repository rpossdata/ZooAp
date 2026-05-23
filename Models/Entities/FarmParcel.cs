namespace ZooAPI.Models.Entities;

/// <summary>
/// Powiązanie działki z gospodarstwem i typem uprawy.
/// </summary>
public class FarmParcel
{
    public int Id { get; set; }
    public int FarmId { get; set; }
    public int ParcelId { get; set; }
    public string CropType { get; set; } = string.Empty;

    public Farm Farm { get; set; } = null!;
    public Parcel Parcel { get; set; } = null!;
}

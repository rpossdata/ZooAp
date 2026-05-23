namespace ZooAPI.Models.Entities;

/// <summary>
/// Gospodarstwo rolne – właściciel działek przypisywanych przez FarmParcel.
/// </summary>
public class Farm
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<FarmParcel> FarmParcels { get; set; } = new List<FarmParcel>();
}

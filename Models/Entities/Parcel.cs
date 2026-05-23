using NetTopologySuite.Geometries;

namespace ZooAPI.Models.Entities;

/// <summary>
/// Działka rolna z geometrią przestrzenną (Polygon, SRID 4326).
/// Powierzchnia AreaHa jest wyliczana w bazie przez PostGIS (geography).
/// </summary>
public class Parcel
{
    public int Id { get; set; }
    public string ParcelNumber { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;

    /// <summary>Geometria działki – typ spatial PostGIS, nie string.</summary>
    public Polygon Geometry { get; set; } = null!;

    /// <summary>Powierzchnia w hektarach (obliczana przez PostGIS lub przy imporcie).</summary>
    public double AreaHa { get; set; }

    public ICollection<FarmParcel> FarmParcels { get; set; } = new List<FarmParcel>();
}

using NetTopologySuite.Geometries;

namespace ZooAPI.Mapping;

/// <summary>
/// Oblicza powierzchnię w hektarach dla geometrii WGS84 (przybliżenie metryczne).
/// Używane przy imporcie GeoJSON zanim rekord trafi do bazy z PostGIS.
/// </summary>
public static class GeometryHelper
{
    private const double MetersPerDegreeLat = 111_320.0;

    public static double CalculateAreaHectares(Polygon polygon)
    {
        if (polygon.IsEmpty)
            return 0;

        var normalized = (Polygon)polygon.Copy();
        normalized.SRID = 4326;

        // Shoelace w stopniach + skala zależna od szerokości geograficznej
        var ring = normalized.ExteriorRing;
        var coords = ring.Coordinates;
        if (coords.Length < 4)
            return 0;

        double areaDeg2 = 0;
        for (int i = 0; i < coords.Length - 1; i++)
        {
            areaDeg2 += coords[i].X * coords[i + 1].Y - coords[i + 1].X * coords[i].Y;
        }
        areaDeg2 = Math.Abs(areaDeg2) / 2.0;

        var centroid = normalized.Centroid;
        var latRad = centroid.Y * Math.PI / 180.0;
        var metersPerDegreeLon = MetersPerDegreeLat * Math.Cos(latRad);

        var areaM2 = areaDeg2 * MetersPerDegreeLat * metersPerDegreeLon;
        return Math.Round(areaM2 / 10_000.0, 4);
    }
}

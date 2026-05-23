using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using ZooAPI.Mapping;
using ZooAPI.Models.Entities;

namespace ZooAPI.Data.Seeding;

/// <summary>
/// Seed przykładowych działek (tylko gdy tabela Parcels jest pusta).
/// Współrzędne w okolicy Mazowsza (EPSG:4326).
/// </summary>
public static class ParcelSeedData
{
    private static readonly GeometryFactory Factory = new(new PrecisionModel(), 4326);

    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        if (await context.Parcels.AnyAsync())
            return;

        var parcels = new[]
        {
            CreateParcel("DZ-001", "Północ", new[]
            {
                new Coordinate(20.9500, 52.1500),
                new Coordinate(20.9600, 52.1500),
                new Coordinate(20.9600, 52.1560),
                new Coordinate(20.9500, 52.1560),
                new Coordinate(20.9500, 52.1500)
            }),
            CreateParcel("DZ-002", "Południe", new[]
            {
                new Coordinate(20.9620, 52.1480),
                new Coordinate(20.9720, 52.1480),
                new Coordinate(20.9720, 52.1540),
                new Coordinate(20.9620, 52.1540),
                new Coordinate(20.9620, 52.1480)
            }),
            CreateParcel("DZ-003", "Wschód", new[]
            {
                new Coordinate(20.9680, 52.1550),
                new Coordinate(20.9780, 52.1550),
                new Coordinate(20.9780, 52.1610),
                new Coordinate(20.9680, 52.1610),
                new Coordinate(20.9680, 52.1550)
            })
        };

        context.Parcels.AddRange(parcels);
        await context.SaveChangesAsync();
    }

    private static Parcel CreateParcel(string number, string region, Coordinate[] coordinates)
    {
        var polygon = Factory.CreatePolygon(coordinates);
        return new Parcel
        {
            ParcelNumber = number,
            RegionName = region,
            Geometry = polygon,
            AreaHa = GeometryHelper.CalculateAreaHectares(polygon)
        };
    }
}

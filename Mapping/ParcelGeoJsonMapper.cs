using System.Text.Json;
using System.Text.Json.Nodes;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using ZooAPI.Models.Entities;

namespace ZooAPI.Mapping;

/// <summary>
/// Mapowanie między encjami Parcel a formatem GeoJSON (FeatureCollection) dla Leaflet.
/// </summary>
public static class ParcelGeoJsonMapper
{
    private static readonly GeoJsonWriter GeoJsonWriter = new();
    private static readonly GeoJsonReader GeoJsonReader = new();

    public static JsonObject ToFeatureCollection(IEnumerable<Parcel> parcels)
    {
        var features = new JsonArray();

        foreach (var parcel in parcels)
        {
            features.Add(ToFeature(parcel));
        }

        return new JsonObject
        {
            ["type"] = "FeatureCollection",
            ["features"] = features
        };
    }

    public static JsonObject ToFeature(Parcel parcel)
    {
        var geometryJson = GeoJsonWriter.Write(parcel.Geometry);
        var geometryNode = JsonNode.Parse(geometryJson)!;

        return new JsonObject
        {
            ["type"] = "Feature",
            ["id"] = parcel.Id,
            ["geometry"] = geometryNode,
            ["properties"] = new JsonObject
            {
                ["id"] = parcel.Id,
                ["parcelNumber"] = parcel.ParcelNumber,
                ["regionName"] = parcel.RegionName,
                ["areaHa"] = parcel.AreaHa
            }
        };
    }

    /// <summary>
    /// Parsuje pojedynczy Feature z GeoJSON i zwraca encję Parcel (bez Id).
    /// </summary>
    public static bool TryParseFeature(JsonElement featureElement, out Parcel? parcel, out string? error)
    {
        parcel = null;
        error = null;

        if (featureElement.TryGetProperty("type", out var typeEl) &&
            typeEl.GetString() != "Feature")
        {
            error = "Element nie jest typu Feature.";
            return false;
        }

        if (!featureElement.TryGetProperty("geometry", out var geometryEl))
        {
            error = "Brak właściwości geometry.";
            return false;
        }

        if (geometryEl.TryGetProperty("type", out var geomType) &&
            geomType.GetString() != "Polygon")
        {
            error = "Obsługiwany jest wyłącznie typ geometrii Polygon.";
            return false;
        }

        Geometry geometry;
        try
        {
            geometry = GeoJsonReader.Read<Geometry>(geometryEl.GetRawText());
        }
        catch (Exception ex)
        {
            error = $"Niepoprawna geometria: {ex.Message}";
            return false;
        }

        if (geometry is not Polygon polygon)
        {
            error = "Geometria musi być wielokątem (Polygon).";
            return false;
        }

        polygon.SRID = 4326;

        var props = featureElement.TryGetProperty("properties", out var p) ? p : default;

        var parcelNumber = GetStringProperty(props, "parcelNumber", "ParcelNumber")
            ?? $"IMPORT-{Guid.NewGuid():N}"[..20];
        var regionName = GetStringProperty(props, "regionName", "RegionName") ?? "Nieznany";

        parcel = new Parcel
        {
            ParcelNumber = parcelNumber,
            RegionName = regionName,
            Geometry = polygon,
            AreaHa = GeometryHelper.CalculateAreaHectares(polygon)
        };

        return true;
    }

    public static bool TryParseFeatureCollection(string json, out List<Parcel> parcels, out List<string> errors)
    {
        parcels = new List<Parcel>();
        errors = new List<string>();

        JsonDocument doc;
        try
        {
            doc = JsonDocument.Parse(json);
        }
        catch (Exception ex)
        {
            errors.Add($"Niepoprawny JSON: {ex.Message}");
            return false;
        }

        using (doc)
        {
            var root = doc.RootElement;
            if (!root.TryGetProperty("type", out var rootType) || rootType.GetString() != "FeatureCollection")
            {
                errors.Add("Plik musi być typu FeatureCollection.");
                return false;
            }

            if (!root.TryGetProperty("features", out var features) || features.ValueKind != JsonValueKind.Array)
            {
                errors.Add("Brak tablicy features.");
                return false;
            }

            var index = 0;
            foreach (var feature in features.EnumerateArray())
            {
                if (TryParseFeature(feature, out var parcel, out var error) && parcel != null)
                {
                    parcels.Add(parcel);
                }
                else
                {
                    errors.Add($"Feature[{index}]: {error ?? "nieznany błąd"}");
                }
                index++;
            }
        }

        return parcels.Count > 0;
    }

    private static string? GetStringProperty(JsonElement props, params string[] names)
    {
        if (props.ValueKind != JsonValueKind.Object)
            return null;

        foreach (var name in names)
        {
            if (props.TryGetProperty(name, out var el) && el.ValueKind == JsonValueKind.String)
                return el.GetString();
        }
        return null;
    }
}

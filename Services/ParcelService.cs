using System.Text;
using System.Text.Json.Nodes;
using ZooAPI.Mapping;
using ZooAPI.Models.DTOs;
using ZooAPI.Models.Entities;
using ZooAPI.Repositories;

namespace ZooAPI.Services;

public class ParcelService : IParcelService
{
    private readonly IParcelRepository _parcelRepository;

    public ParcelService(IParcelRepository parcelRepository)
    {
        _parcelRepository = parcelRepository;
    }

    public async Task<JsonObject> GetGeoJsonFeatureCollectionAsync(CancellationToken cancellationToken = default)
    {
        var parcels = await _parcelRepository.GetAllAsync(cancellationToken);
        return ParcelGeoJsonMapper.ToFeatureCollection(parcels);
    }

    public async Task<ParcelImportResultDto> ImportFromGeoJsonFileAsync(
        Stream fileStream,
        CancellationToken cancellationToken = default)
    {
        using var reader = new StreamReader(fileStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var json = await reader.ReadToEndAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new ParcelImportResultDto
            {
                Errors = new[] { "Plik GeoJSON jest pusty." }
            };
        }

        if (!ParcelGeoJsonMapper.TryParseFeatureCollection(json, out var parsed, out var parseErrors))
        {
            return new ParcelImportResultDto
            {
                Errors = parseErrors
            };
        }

        var toImport = new List<Parcel>();
        var skipped = 0;
        var importErrors = new List<string>(parseErrors);

        foreach (var parcel in parsed)
        {
            if (await _parcelRepository.ExistsByParcelNumberAsync(parcel.ParcelNumber, cancellationToken))
            {
                skipped++;
                importErrors.Add($"Pominięto duplikat numeru działki: {parcel.ParcelNumber}");
                continue;
            }

            toImport.Add(parcel);
        }

        if (toImport.Count > 0)
        {
            await _parcelRepository.AddRangeAsync(toImport, cancellationToken);
            await _parcelRepository.SaveChangesAsync(cancellationToken);
        }

        return new ParcelImportResultDto
        {
            ImportedCount = toImport.Count,
            SkippedCount = skipped,
            Errors = importErrors
        };
    }
}

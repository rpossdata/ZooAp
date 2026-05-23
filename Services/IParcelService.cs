using System.Text.Json.Nodes;
using ZooAPI.Models.DTOs;

namespace ZooAPI.Services;

public interface IParcelService
{
    Task<JsonObject> GetGeoJsonFeatureCollectionAsync(CancellationToken cancellationToken = default);
    Task<ParcelImportResultDto> ImportFromGeoJsonFileAsync(Stream fileStream, CancellationToken cancellationToken = default);
}

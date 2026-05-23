using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZooAPI.Models.DTOs;
using ZooAPI.Services;

namespace ZooAPI.Controllers;

[ApiController]
[Route("api/parcels")]
[Authorize]
public class ParcelsController : ControllerBase
{
    private readonly IParcelService _parcelService;

    public ParcelsController(IParcelService parcelService)
    {
        _parcelService = parcelService;
    }

    /// <summary>
    /// Zwraca wszystkie działki jako GeoJSON FeatureCollection (kompatybilny z Leaflet).
    /// </summary>
    [HttpGet]
    [Produces("application/geo+json", "application/json")]
    public async Task<ActionResult<JsonObject>> GetParcels(CancellationToken cancellationToken)
    {
        var collection = await _parcelService.GetGeoJsonFeatureCollectionAsync(cancellationToken);
        return Ok(collection);
    }

    /// <summary>
    /// Importuje działki z pliku GeoJSON (FeatureCollection z Polygon).
    /// </summary>
    [HttpPost("import")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ParcelImportResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ParcelImportResultDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ParcelImportResultDto>> ImportParcels(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new ParcelImportResultDto { Errors = new[] { "Nie przesłano pliku." } });

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not ".json" and not ".geojson")
        {
            return BadRequest(new ParcelImportResultDto
            {
                Errors = new[] { "Dozwolone rozszerzenia: .json, .geojson" }
            });
        }

        await using var stream = file.OpenReadStream();
        var result = await _parcelService.ImportFromGeoJsonFileAsync(stream, cancellationToken);

        if (result.ImportedCount == 0 && result.Errors.Count > 0)
            return BadRequest(result);

        return Ok(result);
    }
}

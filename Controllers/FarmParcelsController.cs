using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZooAPI.Models.DTOs;
using ZooAPI.Services;

namespace ZooAPI.Controllers;

[ApiController]
[Route("api/farm-parcels")]
[Authorize]
public class FarmParcelsController : ControllerBase
{
    private readonly IFarmParcelService _farmParcelService;

    public FarmParcelsController(IFarmParcelService farmParcelService)
    {
        _farmParcelService = farmParcelService;
    }

    /// <summary>
    /// Przypisuje działkę do gospodarstwa z określonym typem uprawy.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(FarmParcelResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FarmParcelResponseDto>> CreateFarmParcel(
        [FromBody] CreateFarmParcelDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var (result, error, statusCode) = await _farmParcelService.AssignParcelAsync(dto, cancellationToken);

        if (result == null)
            return StatusCode(statusCode, new { message = error });

        return StatusCode(statusCode, result);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZooAPI.Models.DTOs;
using ZooAPI.Services;

namespace ZooAPI.Controllers;

[ApiController]
[Route("api/farms")]
[Authorize]
public class FarmsController : ControllerBase
{
    private readonly IFarmService _farmService;

    public FarmsController(IFarmService farmService)
    {
        _farmService = farmService;
    }

    /// <summary>Lista gospodarstw (np. do przypisywania działek).</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FarmDto>>> GetFarms(CancellationToken cancellationToken)
    {
        var farms = await _farmService.GetAllAsync(cancellationToken);
        return Ok(farms);
    }
}

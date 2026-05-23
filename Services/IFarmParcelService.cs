using ZooAPI.Models.DTOs;

namespace ZooAPI.Services;

public interface IFarmParcelService
{
    Task<(FarmParcelResponseDto? Result, string? Error, int StatusCode)> AssignParcelAsync(
        CreateFarmParcelDto dto,
        CancellationToken cancellationToken = default);
}

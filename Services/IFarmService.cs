using ZooAPI.Models.DTOs;

namespace ZooAPI.Services;

public interface IFarmService
{
    Task<IReadOnlyList<FarmDto>> GetAllAsync(CancellationToken cancellationToken = default);
}

using ZooAPI.Models.DTOs;
using ZooAPI.Repositories;

namespace ZooAPI.Services;

public class FarmService : IFarmService
{
    private readonly IFarmRepository _farmRepository;

    public FarmService(IFarmRepository farmRepository)
    {
        _farmRepository = farmRepository;
    }

    public async Task<IReadOnlyList<FarmDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var farms = await _farmRepository.GetAllAsync(cancellationToken);
        return farms.Select(f => new FarmDto { Id = f.Id, Name = f.Name }).ToList();
    }
}

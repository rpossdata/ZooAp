using ZooAPI.Models.Entities;

namespace ZooAPI.Repositories;

public interface IFarmRepository
{
    Task<IReadOnlyList<Farm>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<Farm?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}

using ZooAPI.Models.Entities;

namespace ZooAPI.Repositories;

public interface IFarmParcelRepository
{
    Task<bool> ExistsAssignmentAsync(int farmId, int parcelId, CancellationToken cancellationToken = default);
    Task<FarmParcel> AddAsync(FarmParcel farmParcel, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

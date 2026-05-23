using ZooAPI.Models.Entities;

namespace ZooAPI.Repositories;

public interface IParcelRepository
{
    Task<IReadOnlyList<Parcel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Parcel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByParcelNumberAsync(string parcelNumber, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<Parcel> parcels, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

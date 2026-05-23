using Microsoft.EntityFrameworkCore;
using ZooAPI.Data;
using ZooAPI.Models.Entities;

namespace ZooAPI.Repositories;

public class FarmParcelRepository : IFarmParcelRepository
{
    private readonly ApplicationDbContext _context;

    public FarmParcelRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<bool> ExistsAssignmentAsync(int farmId, int parcelId, CancellationToken cancellationToken = default)
    {
        return _context.FarmParcels.AnyAsync(
            fp => fp.FarmId == farmId && fp.ParcelId == parcelId,
            cancellationToken);
    }

    public async Task<FarmParcel> AddAsync(FarmParcel farmParcel, CancellationToken cancellationToken = default)
    {
        var entry = await _context.FarmParcels.AddAsync(farmParcel, cancellationToken);
        return entry.Entity;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

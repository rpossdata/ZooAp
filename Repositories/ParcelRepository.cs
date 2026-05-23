using Microsoft.EntityFrameworkCore;
using ZooAPI.Data;
using ZooAPI.Models.Entities;

namespace ZooAPI.Repositories;

public class ParcelRepository : IParcelRepository
{
    private readonly ApplicationDbContext _context;

    public ParcelRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Parcel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Parcels
            .AsNoTracking()
            .OrderBy(p => p.ParcelNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<Parcel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Parcels.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<bool> ExistsByParcelNumberAsync(string parcelNumber, CancellationToken cancellationToken = default)
    {
        return await _context.Parcels.AnyAsync(p => p.ParcelNumber == parcelNumber, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<Parcel> parcels, CancellationToken cancellationToken = default)
    {
        await _context.Parcels.AddRangeAsync(parcels, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

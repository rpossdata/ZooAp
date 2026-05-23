using Microsoft.EntityFrameworkCore;
using ZooAPI.Data;
using ZooAPI.Models.Entities;

namespace ZooAPI.Repositories;

public class FarmRepository : IFarmRepository
{
    private readonly ApplicationDbContext _context;

    public FarmRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Farm>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Farms
            .AsNoTracking()
            .OrderBy(f => f.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Farms.AnyAsync(f => f.Id == id, cancellationToken);
    }

    public Task<Farm?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Farms.FindAsync(new object[] { id }, cancellationToken).AsTask();
    }
}

using Gymlio.Domain.Entities.Membership;
using Gymlio.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gymlio.Infrastructure.Persistence.Repositories;

public class MembershipRepository : Repository<Membership>, IMembershipRepository
{
    public MembershipRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Membership>> GetMembershipsAsync(int pageNumber, int pageSize, CancellationToken ct = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;

        return await _dbSet
            .Include(m => m.Amenities)  // Include related data
            .OrderBy(m => m.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    // Override GetByIdAsync to include related data
    public override async Task<Membership?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _dbSet
            .Include(m => m.Amenities)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }
    
    // NO SaveChangesAsync, NO CreateAsync - inherited from base
}
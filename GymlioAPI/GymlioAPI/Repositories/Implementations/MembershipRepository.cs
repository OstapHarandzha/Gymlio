using GymlioAPI.Data;
using GymlioAPI.DTO;
using GymlioAPI.Models.Membership;
using GymlioAPI.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace GymlioAPI.Repositories.Implementations;

public class MembershipRepository(
    ApplicationDbContext dbContext) : IMembershipRepository
{
    public async Task CreateAsync(Membership membership, CancellationToken ct)
    {
        await dbContext.Memberships.AddAsync(membership, ct);
        
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<Membership>> GetMembershipsAsync(int pageNumber, int pageSize, CancellationToken ct)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        
        return await dbContext.Memberships
            .OrderBy(m => m.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<Membership?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await dbContext.Memberships.FirstOrDefaultAsync(m => m.Id == id, ct);
    }

    public void Delete(Membership membership)
    {
        dbContext.Memberships.Remove(membership);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await dbContext.SaveChangesAsync(ct);
    }
}
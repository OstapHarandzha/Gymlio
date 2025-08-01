using GymlioAPI.Data;
using GymlioAPI.Models.Membership;
using GymlioAPI.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace GymlioAPI.Repositories.Implementations;

public class MembershipRepository(
    ApplicationDbContext dbContext) : IMembershipRepository
{
    public async Task CreateAsync(Membership membership)
    {
        await dbContext.Memberships.AddAsync(membership);
        
        await dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<Membership>> GetAllAsync()
    {
        return await dbContext.Memberships
            .OrderBy(m => m.Id)
            .ToListAsync();
    }
}
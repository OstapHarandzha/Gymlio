using GymlioAPI.Models.Membership;

namespace GymlioAPI.Repositories.Abstractions;

public interface IMembershipRepository
{
    Task CreateAsync(Membership membership);
    Task<IEnumerable<Membership>> GetAllAsync();
}
using Gymlio.Domain.Entities.Membership;

namespace Gymlio.Domain.Interfaces;

public interface IMembershipRepository : IRepository<Membership>
{
    Task<IEnumerable<Membership>> GetMembershipsAsync(int pageNumber, int pageSize, CancellationToken ct = default);
}
using GymlioAPI.DTO;
using GymlioAPI.Models.Membership;

namespace GymlioAPI.Repositories.Abstractions;

public interface IMembershipRepository
{
    Task CreateAsync(Membership membership, CancellationToken ct);
    Task<IEnumerable<Membership>> GetMembershipsAsync(int pageNumber, int pageSize, CancellationToken ct);
    Task<Membership?> GetByIdAsync(int id, CancellationToken ct);
    void Delete(Membership membership);
    Task SaveChangesAsync(CancellationToken ct);
}
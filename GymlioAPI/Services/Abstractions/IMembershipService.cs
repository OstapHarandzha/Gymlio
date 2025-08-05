using GymlioAPI.DTO;
using GymlioAPI.Models.Membership;

namespace GymlioAPI.Services.Abstractions;

public interface IMembershipService
{
    Task CreateMembershipAsync(CreateMembershipDto createMembershipDto, CancellationToken ct);
    Task<IEnumerable<MembershipDto>> GetMembershipsAsync(int pageNumber, int pageSize, CancellationToken ct);
    
    Task<MembershipDto> GetByIdAsync(int id, CancellationToken ct);
}
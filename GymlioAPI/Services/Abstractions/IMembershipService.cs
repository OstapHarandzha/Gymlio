using GymlioAPI.DTO;
using GymlioAPI.Models.Membership;

namespace GymlioAPI.Services.Abstractions;

public interface IMembershipService
{
    Task CreateMembershipAsync(MembershipDto membershipDto);
    Task<IEnumerable<Membership>> GetAllMembershipsAsync();
}
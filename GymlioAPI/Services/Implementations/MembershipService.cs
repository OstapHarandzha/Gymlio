using GymlioAPI.DTO;
using GymlioAPI.Models.Membership;
using GymlioAPI.Repositories.Abstractions;
using GymlioAPI.Repositories.Implementations;
using GymlioAPI.Services.Abstractions;

namespace GymlioAPI.Services.Implementations;

public class MembershipService(
    IMembershipRepository membershipRepository) : IMembershipService
{
    public async Task CreateMembershipAsync(MembershipDto membershipDto, CancellationToken ct) {
        var membership = membershipDto.ToMembership();
        
        await membershipRepository.CreateAsync(membership, ct);
    }

    public async Task<IEnumerable<MembershipDto>> GetMembershipsAsync(int pageNumber, int pageSize, CancellationToken ct)
    {
        var memberships = await membershipRepository.GetMembershipsAsync(pageNumber, pageSize, ct);
        var membershipDtos = memberships.Select(m => m.ToMembershipDto());
        return membershipDtos;
    }
}
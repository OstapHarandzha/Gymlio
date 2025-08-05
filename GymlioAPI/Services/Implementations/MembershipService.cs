using GymlioAPI.DTO;
using GymlioAPI.Exceptions;
using GymlioAPI.Models.Membership;
using GymlioAPI.Repositories.Abstractions;
using GymlioAPI.Repositories.Implementations;
using GymlioAPI.Services.Abstractions;

namespace GymlioAPI.Services.Implementations;

public class MembershipService(
    IMembershipRepository membershipRepository) : IMembershipService
{
    public async Task CreateMembershipAsync(CreateMembershipDto createMembershipDto, CancellationToken ct) {
        var membership = createMembershipDto.ToMembership();
        
        await membershipRepository.CreateAsync(membership, ct);
    }

    public async Task<IEnumerable<MembershipDto>> GetMembershipsAsync(int pageNumber, int pageSize, CancellationToken ct)
    {
        var memberships = await membershipRepository.GetMembershipsAsync(pageNumber, pageSize, ct);
        var membershipDtos = memberships.Select(m => m.ToMembershipDto());
        return membershipDtos;
    }

    public async Task<MembershipDto> GetByIdAsync(int id, CancellationToken ct)
    {
        var membership = await membershipRepository.GetByIdAsync(id, ct);
        if (membership == null)
            throw new NotFoundException("Membership not found");

        var membershipDto = membership.ToMembershipDto();
        return membershipDto;
    }
}
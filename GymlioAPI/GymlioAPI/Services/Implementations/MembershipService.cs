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
        if (memberships == null)
        {
            return Enumerable.Empty<MembershipDto>();
        }
        var membershipDtos = memberships.Select(m => m.ToMembershipDto());
        return membershipDtos;
    }

    public async Task<MembershipDto> GetByIdAsync(int id, CancellationToken ct)
    {
        var membership = await membershipRepository.GetByIdAsync(id, ct);
        if (membership == null)
            throw new NotFoundException($"Membership not found. Id: {id}. Requested at: {DateTime.UtcNow}");

        var membershipDto = membership.ToMembershipDto();
        return membershipDto;
    }

    public async Task UpdateById(int id, UpdateMembershipDto updateMembershipDto, CancellationToken ct)
    {
        var currentMembership = await membershipRepository.GetByIdAsync(id, ct);
        if (currentMembership == null)
            throw new NotFoundException($"Membership not found. Id: {id}. Requested at: {DateTime.UtcNow}");

        var newMembership = updateMembershipDto.ToMembership();
        currentMembership.UpdateMembership(newMembership);

        await membershipRepository.SaveChangesAsync(ct);
    }

    public async Task DeleteById(int id, CancellationToken ct)
    {
        var membership = await membershipRepository.GetByIdAsync(id, ct);
        if (membership == null)
            throw new NotFoundException($"Membership not found. Id: {id}. Requested at: {DateTime.UtcNow}");

        membershipRepository.Delete(membership);
        
        await membershipRepository.SaveChangesAsync(ct);
    }
}
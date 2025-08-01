using GymlioAPI.DTO;
using GymlioAPI.Models.Membership;
using GymlioAPI.Repositories.Abstractions;
using GymlioAPI.Repositories.Implementations;
using GymlioAPI.Services.Abstractions;

namespace GymlioAPI.Services.Implementations;

public class MembershipService(
    IMembershipRepository membershipRepository) : IMembershipService
{
    public async Task CreateMembershipAsync(MembershipDto membershipDto)
    {
        var membership = new Membership
        {
            MembershipName = membershipDto.MembershipName,
            Price = membershipDto.Price,
            AmountOfPersonalTrainingsPerWeek = membershipDto.AmountOfPersonalTrainingsPerWeek,
            Description = membershipDto.Description
        };
        
        await membershipRepository.CreateAsync(membership);
    }

    public Task<IEnumerable<Membership>> GetAllMembershipsAsync()
    {
        return membershipRepository.GetAllAsync();
    }
}
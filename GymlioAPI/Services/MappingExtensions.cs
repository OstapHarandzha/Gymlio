using GymlioAPI.DTO;
using GymlioAPI.Models.Membership;

namespace GymlioAPI.Services;

public static class MappingExtensions
{
    public static Membership ToMembership(this MembershipDto membershipDto)
    {
        return new Membership
        {
            Id = membershipDto.Id,
            MembershipName = membershipDto.MembershipName,
            Price = membershipDto.Price,
            AmountOfPersonalTrainingsPerWeek = membershipDto.AmountOfPersonalTrainingsPerWeek,
            Description = membershipDto.Description
        };
    }
    
    public static MembershipDto ToMembershipDto(this Membership membership)
    {
        return new MembershipDto
        {
            Id = membership.Id,
            MembershipName = membership.MembershipName,
            Price = membership.Price,
            AmountOfPersonalTrainingsPerWeek = membership.AmountOfPersonalTrainingsPerWeek,
            Description = membership.Description
        };
    }
}
using Gymlio.Application.DTOs;
using Gymlio.Domain.Entities.Membership;

namespace Gymlio.Application.Mappings;

public static class MappingExtensions
{
    public static Membership ToMembership(this CreateMembershipDto membershipDto)
    {
        return new Membership
        {
            MembershipName = membershipDto.MembershipName,
            Price = membershipDto.Price,
            AmountOfPersonalTrainingsPerWeek = membershipDto.AmountOfPersonalTrainingsPerWeek,
            Description = membershipDto.Description
        };
    }
    
    public static Membership ToMembership(this UpdateMembershipDto membershipDto)
    {
        return new Membership
        {
            MembershipName = membershipDto.MembershipName,
            Price = membershipDto.Price,
            AmountOfPersonalTrainingsPerWeek = membershipDto.AmountOfPersonalTrainingsPerWeek,
            Description = membershipDto.Description
        };
    }

    public static void UpdateMembership(this Membership currentMembership, Membership newMembership)
    {
        currentMembership.MembershipName = newMembership.MembershipName;
        currentMembership.Price = newMembership.Price;
        currentMembership.AmountOfPersonalTrainingsPerWeek = newMembership.AmountOfPersonalTrainingsPerWeek;
        currentMembership.Description = newMembership.Description;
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
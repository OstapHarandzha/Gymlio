namespace Gymlio.Application.DTOs;

public class UpdateMembershipDto
{
    public string MembershipName { get; set; }

    public decimal Price { get; set; }

    public int AmountOfPersonalTrainingsPerWeek { get; set; }
    
    public string Description { get; set; }
}
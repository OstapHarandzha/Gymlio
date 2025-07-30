using System.Collections.ObjectModel;

namespace GymlioAPI.Models.Membership;

public class Membership
{
    public int MembershipId { get; set; }
    
    public string MembershipName { get; set; }

    public decimal Price { get; set; }

    public int AmountOfPersonalTrainingsPerWeek { get; set; }
    
    public string Description { get; set; }
    
    public ICollection<Amenity> Amenties { get; set; } = new Collection<Amenity>();
    public ICollection<User> Users { get; set; } = new Collection<User>();
}
using System.Collections.ObjectModel;

namespace Gymlio.Domain.Entities.Membership;

public class Membership
{
    public int Id { get; set; }
    
    public string MembershipName { get; set; }

    public decimal Price { get; set; }

    public int AmountOfPersonalTrainingsPerWeek { get; set; }
    
    public string Description { get; set; }
    
    public ICollection<Amenity> Amenities { get; set; } = new Collection<Amenity>();
    public ICollection<User> Users { get; set; } = new Collection<User>();
}
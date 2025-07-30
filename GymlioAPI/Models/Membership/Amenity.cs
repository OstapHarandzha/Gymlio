using System.Collections.ObjectModel;

namespace GymlioAPI.Models.Membership;

public class Amenity
{
    public int AmenityId { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new Collection<Membership>();
}
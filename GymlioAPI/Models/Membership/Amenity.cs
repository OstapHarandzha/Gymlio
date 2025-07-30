using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace GymlioAPI.Models;

public class Amenity
{
    public int AmenityId { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new Collection<Membership>();
}
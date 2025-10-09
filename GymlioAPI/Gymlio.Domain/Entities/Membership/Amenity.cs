using System.Collections.ObjectModel;

namespace Gymlio.Domain.Entities.Membership;

public class Amenity
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new Collection<Membership>();
}
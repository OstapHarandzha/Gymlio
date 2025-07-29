using System.ComponentModel.DataAnnotations;

namespace GymlioAPI.Models;

public class Amenty
{
    [Key]
    public int AmentyId { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string Name { get; set; }
    
    [Required]
    [MaxLength(2000)]
    public string Description { get; set; }
    
    public List<Membership> Memberships { get; set; } = new();
}
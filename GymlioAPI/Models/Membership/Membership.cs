using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymlioAPI.Models;

public class Membership
{
    [Key]
    [MaxLength(255)]
    public string MembershipName { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }
    
    [Required]
    public int AmountOfPersonalTrainingsPerWeek { get; set; }
    
    [Required]
    [MaxLength(2000)]
    public string Description { get; set; }
    
    public ICollection<Amenty> Amenties { get; set; } = new Collection<Amenty>();
    public ICollection<User> Users { get; set; } = new Collection<User>();
}
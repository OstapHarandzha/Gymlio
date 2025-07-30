using System.ComponentModel.DataAnnotations.Schema;

namespace GymlioAPI.Models;

[Table(nameof(GymPass))]
public class GymPass
{
    public int Id { get; set; }
    
    public DateTime Duration { get; set; }
    
    //Foreign key property
    public int ApplicationUserId { get; set; }
    
    [ForeignKey(nameof(ApplicationUserId))]
    public ApplicationUser? ApplicationUser { get; set; }   
}
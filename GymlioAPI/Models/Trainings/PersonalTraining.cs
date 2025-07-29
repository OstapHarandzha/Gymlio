using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymlioAPI.Models;

public class PersonalTraining
{
    [Key]
    public int PersonalTrainingId { get; set; }
    
    [Required]
    public int DurationInMinutes { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalPrice { get; set; }
    
    public string UserId { get; set; }
    public int TrainerId { get; set; }
    
    [ForeignKey("UserId")]
    public User User { get; set; }
    
    [ForeignKey("TrainerId")]
    public Trainer Trainer { get; set; }
}
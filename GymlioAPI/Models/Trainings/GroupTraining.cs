using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymlioAPI.Models;

public class GroupTraining
{
    [Key]
    public int GroupTrainingId { get; set; }
    
    [Required]
    public string GroupTrainingName { get; set; }
    
    [Required]
    public int LimitOfPeople { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }
    
    public List<User> Users { get; set; } = new();
    
    public int TrainerId { get; set; }
    [ForeignKey("TrainerId")]
    public Trainer Trainer { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace GymlioAPI.Models;

public class Trainer
{
    [Key]
    public int TrainerId { get; set; }
    
    [Required]
    public int YearsofExperience { get; set; }
    
    [Required]
    [StringLength(255)]
    public string FirstName { get; set; }
    
    [Required]
    [StringLength(255)]
    public string LastName { get; set; }
    
    [Required]
    [StringLength(255)]
    public string Email { get; set; }
    
    public List<PersonalTraining> PersonalTrainings { get; set; }
    public List<GroupTraining> GroupTrainings { get; set; }
}
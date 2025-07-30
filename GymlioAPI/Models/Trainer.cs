using System.Collections.ObjectModel;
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

    public ICollection<PersonalTraining> PersonalTrainings { get; set; } = new Collection<PersonalTraining>();
    public ICollection<GroupTraining> GroupTrainings { get; set; } = new Collection<GroupTraining>();
}
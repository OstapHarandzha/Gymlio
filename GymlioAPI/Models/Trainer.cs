using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using GymlioAPI.Models.Trainings;

namespace GymlioAPI.Models;

public class Trainer
{
    public int TrainerId { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public int YearsofExperience { get; set; }
    
    public string Email { get; set; }

    public ICollection<PersonalTraining> PersonalTrainings { get; set; } = new Collection<PersonalTraining>();
    public ICollection<GroupTraining> GroupTrainings { get; set; } = new Collection<GroupTraining>();
}
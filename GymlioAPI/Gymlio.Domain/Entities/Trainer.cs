using System.Collections.ObjectModel;
using Gymlio.Domain.Entities.Trainings;

namespace Gymlio.Domain.Entities;

public class Trainer
{
    public int Id { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public int YearsofExperience { get; set; }
    
    public string Email { get; set; }

    public ICollection<PersonalTraining> PersonalTrainings { get; set; } = new Collection<PersonalTraining>();
    public ICollection<GroupTraining> GroupTrainings { get; set; } = new Collection<GroupTraining>();
}
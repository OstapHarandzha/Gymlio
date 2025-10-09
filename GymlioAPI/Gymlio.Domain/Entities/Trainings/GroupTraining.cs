using System.Collections.ObjectModel;

namespace Gymlio.Domain.Entities.Trainings;

public class GroupTraining
{
    public int Id { get; set; }

    public string GroupTrainingName { get; set; }

    public int LimitOfPeople { get; set; }
    
    public decimal Price { get; set; }
    
    public ICollection<User> Users { get; set; } = new Collection<User>();
    
    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; }
}
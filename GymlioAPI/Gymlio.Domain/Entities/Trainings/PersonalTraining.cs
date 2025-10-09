namespace Gymlio.Domain.Entities.Trainings;

public class PersonalTraining
{
    public int Id { get; set; }
    
    public int DurationInMinutes { get; set; }
    
    public decimal TotalPrice { get; set; }
    
    public string UserId { get; set; }
    public User User { get; set; }
    
    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; }
}
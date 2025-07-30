using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymlioAPI.Models;

public class PersonalTraining
{
    public int PersonalTrainingId { get; set; }
    
    public int DurationInMinutes { get; set; }
    
    public decimal TotalPrice { get; set; }
    
    public string UserId { get; set; }
    public User User { get; set; }
    
    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; }
}
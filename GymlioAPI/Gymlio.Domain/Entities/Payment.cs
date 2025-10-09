namespace Gymlio.Domain.Entities;

public class Payment
{
    public int Id { get; set; }
    
    public DateTime PaymentDate { get; set; }
    
    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; }
    
    public string UserId { get; set; }
    public User User { get; set; }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymlioAPI.Models;

public class Payment
{
    public int PaymentId { get; set; }
    
    public DateTime PaymentDate { get; set; }
    
    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; }
    
    public string UserId { get; set; }
    public User User { get; set; }
}
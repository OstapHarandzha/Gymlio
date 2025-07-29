using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymlioAPI.Models;

public class Payment
{
    [Key]
    public int PaymentId { get; set; }
    
    [Required]
    public DateTime PaymentDate { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string PaymentMethod { get; set; }
    
    public string UserId { get; set; }
    
    [ForeignKey("UserId")]
    public User User { get; set; }
}
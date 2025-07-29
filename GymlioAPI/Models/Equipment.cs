using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymlioAPI.Models;

public class Equipment
{
    [Key]
    public int EquipmentId { get; set; }
    
    [Required]
    public string Name { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal MaxWeight { get; set; }
    
    [Required]
    public DateTime BuyDate { get; set; }
    
    public int WarrantyInMonths { get; set; }
}
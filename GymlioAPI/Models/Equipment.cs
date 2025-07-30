using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymlioAPI.Models;

public class Equipment
{
    public int EquipmentId { get; set; }
    
    public string Name { get; set; }
    
    public decimal MaxWeight { get; set; }
    
    public DateTime BuyDate { get; set; }
    
    public int WarrantyInMonths { get; set; }
}
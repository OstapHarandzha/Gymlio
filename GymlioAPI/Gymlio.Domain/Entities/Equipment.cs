namespace Gymlio.Domain.Entities;

public class Equipment
{
    public int Id { get; set; }
    
    public string Name { get; set; }
    
    public decimal MaxWeight { get; set; }
    
    public DateTime BuyDate { get; set; }
    
    public int WarrantyInMonths { get; set; }
}
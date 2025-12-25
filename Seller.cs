namespace TradeSystem.Models;

public class Seller
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public TradePoint TradePoint { get; set; } = null!;
    public decimal Salary { get; set; }
}

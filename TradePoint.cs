namespace TradeSystem.Models;

public class TradePoint
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;
    public double Area { get; set; }
    public decimal Rent { get; set; }
    public decimal Utilities { get; set; }
}

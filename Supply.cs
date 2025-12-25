namespace TradeSystem.Models;

public class Supply
{
    public Supplier Supplier { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
}

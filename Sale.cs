namespace TradeSystem.Models;

public class Sale
{
    public Product Product { get; set; } = null!;
    public Seller Seller { get; set; } = null!;
    public Customer? Customer { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }

    public decimal Sum => Quantity * Price;
}

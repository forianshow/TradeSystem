using System.Collections.ObjectModel;
using TradeSystem.Models;
using TradeSystem.Services;

namespace TradeSystem.ViewModels;

public class MainViewModel
{
    public ObservableCollection<Sale> Sales { get; set; }
    public ObservableCollection<Supply> Supplies { get; set; }
    public ObservableCollection<TradePoint> TradePoints { get; set; }

    public AnalyticsService Analytics { get; }

    public decimal TotalTurnover => Analytics.GetTurnover();
    public decimal ProfitShop1 => Analytics.GetProfit(TradePoints[0]);

    public MainViewModel()
    {
        TradePoints = new()
        {
            new TradePoint { Name="Магазин", Type="Магазин", Rent=30000, Utilities=8000 },
            new TradePoint { Name="Киоск", Type="Киоск", Rent=10000, Utilities=3000 }
        };

        var sellers = new[]
        {
            new Seller { Name="Иванов", Salary=40000, TradePoint=TradePoints[0] },
            new Seller { Name="Петров", Salary=30000, TradePoint=TradePoints[1] }
        };

        var bread = new Product { Name = "Хлеб" };
        var milk = new Product { Name = "Молоко" };

        Sales = new()
        {
            new Sale { Product=bread, Seller=sellers[0], Quantity=5, Price=40 },
            new Sale { Product=milk, Seller=sellers[1], Quantity=3, Price=70 }
        };

        Supplies = new()
        {
            new Supply { Product=bread, Quantity=100, Price=20 }
        };

        Analytics = new AnalyticsService(
            Sales.ToList(),
            Supplies.ToList(),
            sellers.ToList(),
            TradePoints.ToList()
        );
    }
}

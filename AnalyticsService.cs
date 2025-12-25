using System;
using System.Collections.Generic;
using System.Linq;
using TradeSystem.Models;

namespace TradeSystem.Services;

public class AnalyticsService
{
    private readonly List<Sale> _sales;
    private readonly List<Supply> _supplies;
    private readonly List<Seller> _sellers;
    private readonly List<TradePoint> _points;

    public AnalyticsService(
        List<Sale> sales,
        List<Supply> supplies,
        List<Seller> sellers,
        List<TradePoint> points)
    {
        _sales = sales;
        _supplies = supplies;
        _sellers = sellers;
        _points = points;
    }

    // 1. Оборот
    public decimal GetTurnover() =>
        _sales.Sum(s => s.Sum);

    // 2. Продажи по товару
    public int GetProductSales(string productName) =>
        _sales.Where(s => s.Product.Name == productName)
              .Sum(s => s.Quantity);

    // 3. Выработка продавца
    public decimal GetSellerPerformance(string sellerName) =>
        _sales.Where(s => s.Seller.Name == sellerName)
              .Sum(s => s.Sum);

    // 4. Прибыль торговой точки
    public decimal GetProfit(TradePoint point)
    {
        var sales = _sales
            .Where(s => s.Seller.TradePoint == point)
            .Sum(s => s.Sum);

        var expenses = point.Rent + point.Utilities +
                       _sellers.Where(s => s.TradePoint == point)
                               .Sum(s => s.Salary);

        return sales - expenses;
    }

    // 5. Поставки товара
    public int GetSupplyVolume(string productName) =>
        _supplies.Where(s => s.Product.Name == productName)
                 .Sum(s => s.Quantity);

    // 6. Самые активные покупатели
    public List<string> GetTopCustomers()
    {
        return _sales
            .Where(s => s.Customer != null)
            .GroupBy(s => s.Customer!.Name)
            .OrderByDescending(g => g.Sum(x => x.Sum))
            .Select(g => g.Key)
            .ToList();
    }
}

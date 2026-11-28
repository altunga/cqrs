using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Analytics.Models;
using CommerceCqrs.Domain.Enums;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Application.Features.Analytics.Queries;

public sealed class GetSalesDashboardQueryHandler : IQueryHandler<GetSalesDashboardQuery, Result<SalesDashboardModel>>
{
    private readonly IReadDbContext _readDb;

    public GetSalesDashboardQueryHandler(IReadDbContext readDb)
    {
        _readDb = readDb;
    }

    public async ValueTask<Result<SalesDashboardModel>> Handle(
        GetSalesDashboardQuery query,
        CancellationToken cancellationToken)
    {
        var totalCategories = await _readDb.Categories.CountAsync(cancellationToken);
        var activeProducts = await _readDb.Products.CountAsync(p => p.IsActive, cancellationToken);
        var lowStockProducts = await _readDb.Products.CountAsync(p => p.IsActive && p.StockQuantity <= p.ReorderLevel, cancellationToken);
        var totalCustomers = await _readDb.Customers.CountAsync(cancellationToken);

        var orderSummaries = await _readDb.Orders
            .Select(o => new { o.Status, o.TotalAmount })
            .ToListAsync(cancellationToken);

        var totalOrders = orderSummaries.Count;
        var nonCancelledOrders = orderSummaries.Where(o => o.Status != OrderStatus.Cancelled).ToList();
        var totalRevenue = decimal.Round(nonCancelledOrders.Sum(o => o.TotalAmount), 2);
        var avgOrderValue = nonCancelledOrders.Count > 0
            ? decimal.Round(totalRevenue / nonCancelledOrders.Count, 2)
            : 0m;

        var statusBreakdown = orderSummaries
            .GroupBy(o => o.Status)
            .Select(g => new OrderStatusBreakdownModel(g.Key, g.Count(), decimal.Round(g.Sum(x => x.TotalAmount), 2)))
            .OrderBy(x => x.Status)
            .ToList();

        var itemSales = await _readDb.OrderItems
            .Where(oi => oi.Order.Status != OrderStatus.Cancelled)
            .Select(oi => new
            {
                oi.ProductId,
                oi.ProductSku,
                oi.ProductName,
                oi.Product.CategoryId,
                CategoryName = oi.Product.Category.Name,
                oi.Quantity,
                oi.LineTotal
            })
            .ToListAsync(cancellationToken);

        var categoryProductCounts = await _readDb.Categories
            .Select(c => new { c.Id, c.Name, ProductCount = c.Products.Count })
            .ToListAsync(cancellationToken);

        var salesByCategory = itemSales
            .GroupBy(x => x.CategoryId)
            .ToDictionary(g => g.Key, g => (Units: g.Sum(x => x.Quantity), Revenue: decimal.Round(g.Sum(x => x.LineTotal), 2)));

        var categorySales = categoryProductCounts
            .Select(c =>
            {
                salesByCategory.TryGetValue(c.Id, out var stats);
                return new CategorySalesModel(c.Id, c.Name, c.ProductCount, stats.Units, stats.Revenue);
            })
            .OrderByDescending(c => c.Revenue)
            .ToList();

        var topProducts = itemSales
            .GroupBy(x => new { x.ProductId, x.ProductSku, x.ProductName })
            .Select(g => new TopProductModel(
                g.Key.ProductId,
                g.Key.ProductSku,
                g.Key.ProductName,
                g.Sum(x => x.Quantity),
                decimal.Round(g.Sum(x => x.LineTotal), 2)))
            .OrderByDescending(p => p.Revenue)
            .Take(10)
            .ToList();

        return new SalesDashboardModel(
            totalCategories,
            activeProducts,
            lowStockProducts,
            totalCustomers,
            totalOrders,
            totalRevenue,
            avgOrderValue,
            statusBreakdown,
            categorySales,
            topProducts);
    }
}

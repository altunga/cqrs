namespace CommerceCqrs.Application.Features.Analytics.Models;

public sealed record SalesDashboardModel(
    int TotalCategories,
    int ActiveProducts,
    int LowStockProducts,
    int TotalCustomers,
    int TotalOrders,
    decimal TotalRevenue,
    decimal AverageOrderValue,
    IReadOnlyList<OrderStatusBreakdownModel> StatusBreakdown,
    IReadOnlyList<CategorySalesModel> CategorySales,
    IReadOnlyList<TopProductModel> TopProducts);

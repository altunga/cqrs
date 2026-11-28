using CommerceCqrs.Domain.Entities;

namespace CommerceCqrs.Application.Common.Persistence;

/// <summary>
/// Read-only query context (Interface Segregation Principle) returning non-tracking queryables.
/// </summary>
public interface IReadDbContext
{
    IQueryable<Category> Categories { get; }
    IQueryable<Product> Products { get; }
    IQueryable<Customer> Customers { get; }
    IQueryable<Order> Orders { get; }
    IQueryable<OrderItem> OrderItems { get; }
}

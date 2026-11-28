using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext, IReadDbContext, IUnitOfWork
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    // Read-side queryables are always non-tracking for optimal CQRS read throughput
    IQueryable<Category> IReadDbContext.Categories => Categories.AsNoTracking();
    IQueryable<Product> IReadDbContext.Products => Products.AsNoTracking();
    IQueryable<Customer> IReadDbContext.Customers => Customers.AsNoTracking();
    IQueryable<Order> IReadDbContext.Orders => Orders.AsNoTracking();
    IQueryable<OrderItem> IReadDbContext.OrderItems => OrderItems.AsNoTracking();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}

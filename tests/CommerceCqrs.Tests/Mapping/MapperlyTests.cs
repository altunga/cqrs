using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Features.Categories;
using CommerceCqrs.Application.Features.Categories.Commands;
using CommerceCqrs.Application.Features.Customers;
using CommerceCqrs.Application.Features.Customers.Commands;
using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Application.Features.Orders;
using CommerceCqrs.Application.Features.Products;
using CommerceCqrs.Application.Features.Products.Commands;
using CommerceCqrs.Domain.Entities;
using CommerceCqrs.Domain.Enums;
using CommerceCqrs.Domain.ValueObjects;
using Xunit;

namespace CommerceCqrs.Tests.Mapping;

public sealed class MapperlyTests
{
    private readonly CategoryMapper _categoryMapper = new();
    private readonly ProductMapper _productMapper = new();
    private readonly CustomerMapper _customerMapper = new();
    private readonly OrderMapper _orderMapper = new();

    [Fact]
    public void CategoryMapper_Maps_Entity_To_Model_And_Back_And_Applies_Update()
    {
        var command = new CreateCategoryCommand("Wearables", "wearables", "Smart watches", 5, true);
        var entity = _categoryMapper.ToEntity(command);
        var originalId = entity.Id;
        var createdAt = DateTimeOffset.UtcNow.AddDays(-2);
        entity.CreatedAtUtc = createdAt;

        var model = _categoryMapper.ToModel(entity);
        Assert.Equal(originalId, model.Id);
        Assert.Equal("Wearables", model.Name);
        Assert.Equal("wearables", model.Slug);
        Assert.Equal(5, model.DisplayOrder);

        var update = new UpdateCategoryCommand(originalId, "Smart Wearables", "smart-wearables", "Updated desc", 2, false);
        _categoryMapper.ApplyUpdate(update, entity);

        Assert.Equal(originalId, entity.Id);
        Assert.Equal(createdAt, entity.CreatedAtUtc);
        Assert.Equal("Smart Wearables", entity.Name);
        Assert.Equal("smart-wearables", entity.Slug);
        Assert.False(entity.IsActive);
    }

    [Fact]
    public void ProductMapper_Preserves_Sku_And_Id_On_ApplyUpdate_And_Flattens_CategoryName()
    {
        var categoryId = Guid.CreateVersion7();
        var command = new CreateProductCommand(
            "ELC-9999",
            "USB4 Hub",
            "10-in-1 hub",
            89.99m,
            "USD",
            5,
            10,
            0.35m,
            true,
            true,
            categoryId);

        var entity = _productMapper.ToEntity(command);
        entity.Category = new Category { Id = categoryId, Name = "Electronics" };

        var model = _productMapper.ToModel(entity);
        Assert.Equal("Electronics", model.CategoryName);
        Assert.True(model.IsLowStock);
        Assert.Equal("ELC-9999", model.Sku);

        var originalId = entity.Id;
        var update = new UpdateProductCommand(
            originalId,
            "USB4 Pro Hub",
            "12-in-1 hub",
            109.99m,
            "USD",
            25,
            10,
            0.40m,
            true,
            false,
            categoryId);

        _productMapper.ApplyUpdate(update, entity);

        Assert.Equal(originalId, entity.Id);
        Assert.Equal("ELC-9999", entity.Sku);
        Assert.Equal("USB4 Pro Hub", entity.Name);
        Assert.Equal(109.99m, entity.Price);
        Assert.False(entity.IsLowStock);
    }

    [Fact]
    public void CustomerMapper_Maps_Owned_Address_Bidirectionally()
    {
        var command = new CreateCustomerCommand(
            "Ada",
            "Lovelace",
            "ada@analytical.io",
            "+1-555-0101",
            CustomerTier.Platinum,
            new AddressModel("10 Fleet St", "London", "LN", "EC4Y 1AA", "UK"));

        var entity = _customerMapper.ToEntity(command);
        var model = _customerMapper.ToModel(entity);

        Assert.Equal("Ada Lovelace", model.FullName);
        Assert.Equal(CustomerTier.Platinum, model.Tier);
        Assert.Equal("London", model.ShippingAddress.City);
    }

    [Fact]
    public void OrderMapper_Flattens_Customer_And_Items_Count()
    {
        var customer = new Customer
        {
            FirstName = "Grace",
            LastName = "Hopper",
            Email = "grace@compiler.org"
        };

        var order = new Order
        {
            OrderNumber = "ORD-20261128-0001",
            CustomerId = customer.Id,
            Customer = customer,
            Status = OrderStatus.Confirmed,
            Currency = "USD",
            ShippingAddress = new Address("1 Navy Way", "Arlington", "VA", "22201", "USA"),
            OrderedAtUtc = DateTimeOffset.UtcNow,
            Items =
            [
                new OrderItem { ProductSku = "ELC-0001", ProductName = "Charger", UnitPrice = 50m, Quantity = 2, LineTotal = 100m }
            ]
        };
        order.RecalculateTotals(0.10m);

        var model = _orderMapper.ToModel(order);
        var summary = _orderMapper.ToSummaryModel(order);

        Assert.Equal("Grace Hopper", model.CustomerName);
        Assert.Equal("grace@compiler.org", model.CustomerEmail);
        Assert.Single(model.Items);
        Assert.Equal(1, summary.ItemCount);
        Assert.Equal(102.99m, summary.TotalAmount);
    }
}

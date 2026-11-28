using CommerceCqrs.Application.Features.Customers;
using CommerceCqrs.Application.Features.Customers.Commands;
using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Application.Features.Orders;
using CommerceCqrs.Application.Features.Orders.Commands;
using CommerceCqrs.Application.Features.Orders.Models;
using CommerceCqrs.Application.Features.Products;
using CommerceCqrs.Application.Features.Products.Commands;
using CommerceCqrs.Application.Features.Products.Queries;
using CommerceCqrs.Domain.Enums;
using Xunit;

namespace CommerceCqrs.Tests.Validation;

public sealed class ValidatorTests
{
    [Fact]
    public void CreateProductValidator_Rejects_Invalid_Sku_And_Negative_Price()
    {
        var validator = new CreateProductCommandValidator();
        var invalidCommand = new CreateProductCommand(
            "bad sku!",
            "",
            "Desc",
            -10m,
            "US",
            -1,
            -5,
            0m,
            true,
            false,
            Guid.Empty);

        var result = validator.Validate(invalidCommand);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateProductCommand.Sku));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateProductCommand.Name));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateProductCommand.Price));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateProductCommand.Currency));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateProductCommand.StockQuantity));
    }

    [Fact]
    public void GetProductsQueryValidator_Rejects_Invalid_Price_Range_And_SortField()
    {
        var validator = new GetProductsQueryValidator();
        var invalidQuery = new GetProductsQuery(
            Skip: -1,
            Take: 500,
            MinPrice: 200m,
            MaxPrice: 50m,
            SortBy: "invalid_column");

        var result = validator.Validate(invalidQuery);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetProductsQuery.Skip));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetProductsQuery.Take));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetProductsQuery.SortBy));
    }

    [Fact]
    public void PlaceOrderValidator_Validates_Nested_Items_And_Address()
    {
        var validator = new PlaceOrderCommandValidator(
            new CreateOrderItemRequestValidator(),
            new AddressModelValidator());

        var invalidOrder = new PlaceOrderCommand(
            Guid.Empty,
            new AddressModel("", "City", "ST", "12345", "USA"),
            null,
            [new CreateOrderItemRequest(Guid.Empty, 0)]);

        var result = validator.Validate(invalidOrder);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(PlaceOrderCommand.CustomerId));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ShippingAddress.Street"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Items[0]"));
    }

    [Fact]
    public void CreateCustomerValidator_Accepts_Valid_Payload()
    {
        var validator = new CreateCustomerCommandValidator(new AddressModelValidator());
        var valid = new CreateCustomerCommand(
            "Linus",
            "Torvalds",
            "linus@kernel.org",
            "+1-503-555-0199",
            CustomerTier.Gold,
            new AddressModel("123 Penguin Way", "Portland", "OR", "97201", "USA"));

        var result = validator.Validate(valid);
        Assert.True(result.IsValid);
    }
}

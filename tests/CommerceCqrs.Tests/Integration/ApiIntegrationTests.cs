using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using CommerceCqrs.Application.Common.Extensions;
using CommerceCqrs.Application.Common.Models;
using CommerceCqrs.Application.Features.Analytics;
using CommerceCqrs.Application.Features.Analytics.Models;
using CommerceCqrs.Application.Features.Categories;
using CommerceCqrs.Application.Features.Categories.Models;
using CommerceCqrs.Application.Features.Customers;
using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Application.Features.Orders;
using CommerceCqrs.Application.Features.Orders.Commands;
using CommerceCqrs.Application.Features.Orders.Models;
using CommerceCqrs.Application.Features.Products;
using CommerceCqrs.Application.Features.Products.Commands;
using CommerceCqrs.Application.Features.Products.Models;
using CommerceCqrs.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace CommerceCqrs.Tests.Integration;

public sealed class ApiIntegrationTests : IClassFixture<CommerceApiFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client;

    public ApiIntegrationTests(CommerceApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task SeedData_And_AnalyticsDashboard_Return_Rich_Populated_Metrics()
    {
        var health = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);

        var dashboard = await _client.GetFromJsonAsync<SalesDashboardModel>("/api/analytics/dashboard", JsonOptions);
        Assert.NotNull(dashboard);
        Assert.True(dashboard.TotalCategories >= 12);
        Assert.True(dashboard.ActiveProducts >= 120);
        Assert.True(dashboard.LowStockProducts > 0);
        Assert.True(dashboard.TotalCustomers >= 60);
        Assert.True(dashboard.TotalOrders >= 150);
        Assert.True(dashboard.TotalRevenue > 0);
        Assert.Equal(10, dashboard.TopProducts.Count);
    }

    [Fact]
    public async Task OpenApi_Endpoint_Returns_Valid_Document()
    {
        var response = await _client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("/api/products", content);
        Assert.Contains("/api/orders", content);
    }

    [Fact]
    public async Task GetProducts_Supports_SkipTake_Sorting_And_LowStock_Filtering()
    {
        var firstSlice = await _client.GetFromJsonAsync<PagedResult<ProductModel>>(
            "/api/products?skip=0&take=10&sortBy=price&sortDesc=true",
            JsonOptions);

        Assert.NotNull(firstSlice);
        Assert.Equal(0, firstSlice.Skip);
        Assert.Equal(10, firstSlice.Take);
        Assert.Equal(10, firstSlice.Items.Count);
        Assert.False(firstSlice.IsEmpty);
        Assert.True(firstSlice.HasMore);
        Assert.True(firstSlice.TotalCount >= 120);
        Assert.True(firstSlice[0].Price >= firstSlice[^1].Price);

        var secondSlice = await _client.GetFromJsonAsync<PagedResult<ProductModel>>(
            "/api/products?skip=10&take=5&sortBy=price&sortDesc=true",
            JsonOptions);
        Assert.NotNull(secondSlice);
        Assert.Equal(10, secondSlice.Skip);
        Assert.Equal(5, secondSlice.Take);
        Assert.Equal(5, secondSlice.Items.Count);
        Assert.DoesNotContain(secondSlice[0].Id, firstSlice.Items.Select(x => x.Id));

        var bySku = await _client.GetFromJsonAsync<ProductModel>(
            $"/api/products/by-sku/{firstSlice[0].Sku.ToLowerInvariant()}",
            JsonOptions);
        Assert.NotNull(bySku);
        Assert.Equal(firstSlice[0].Id, bySku.Id);

        var lowStock = await _client.GetFromJsonAsync<IReadOnlyList<ProductModel>>(
            "/api/products/low-stock",
            JsonOptions);
        Assert.NotNull(lowStock);
        Assert.NotEmpty(lowStock);
        Assert.All(lowStock, p => Assert.True(p.IsLowStock));
    }

    [Fact]
    public async Task ValidationPipeline_Returns_400_ValidationProblem_On_Invalid_Command()
    {
        var invalid = new CreateProductCommand(
            "bad sku",
            "",
            "",
            -5m,
            "US",
            -1,
            -1,
            0m,
            true,
            false,
            Guid.Empty);

        var response = await _client.PostAsJsonAsync("/api/products", invalid, JsonOptions);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(JsonOptions);
        Assert.NotNull(problem);
        Assert.True(problem.Errors.Count > 0);
    }

    [Fact]
    public async Task Product_Crud_And_Cache_Invalidation_Work_EndToEnd()
    {
        var categories = await _client.GetFromJsonAsync<IReadOnlyList<CategoryModel>>("/api/categories", JsonOptions);
        Assert.NotNull(categories);
        var categoryId = categories[0].Id;

        // Warm distributed cache on first slice query
        var beforeCreate = await _client.GetFromJsonAsync<PagedResult<ProductModel>>(
            "/api/products?skip=0&take=5&search=QuantumTester",
            JsonOptions);
        Assert.NotNull(beforeCreate);
        Assert.True(beforeCreate.IsEmpty);
        Assert.Equal(0, beforeCreate.TotalCount);

        // Create new product -> invalidates products cache group
        var createCommand = new CreateProductCommand(
            "TST-0001",
            "QuantumTester Device",
            "End-to-end test product",
            199.99m,
            "USD",
            30,
            5,
            1.25m,
            true,
            true,
            categoryId);

        var createResp = await _client.PostAsJsonAsync("/api/products", createCommand, JsonOptions);
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
        var created = await createResp.Content.ReadFromJsonAsync<ProductModel>(JsonOptions);
        Assert.NotNull(created);

        // Re-running the same search query must reflect the newly created product (cache invalidated)
        var afterCreate = await _client.GetFromJsonAsync<PagedResult<ProductModel>>(
            "/api/products?skip=0&take=5&search=QuantumTester",
            JsonOptions);
        Assert.NotNull(afterCreate);
        Assert.Equal(1, afterCreate.TotalCount);

        // Update via PUT
        var updatePayload = new
        {
            Name = "QuantumTester Device Pro",
            Description = "Updated description",
            Price = 249.99m,
            Currency = "USD",
            StockQuantity = 40,
            ReorderLevel = 5,
            WeightKg = 1.30m,
            IsActive = true,
            IsFeatured = false,
            CategoryId = categoryId
        };
        var updateResp = await _client.PutAsJsonAsync($"/api/products/{created.Id}", updatePayload, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, updateResp.StatusCode);
        var updated = await updateResp.Content.ReadFromJsonAsync<ProductModel>(JsonOptions);
        Assert.NotNull(updated);
        Assert.Equal("QuantumTester Device Pro", updated.Name);
        Assert.Equal(249.99m, updated.Price);

        // Soft Delete -> subsequent GET returns 404
        var deleteResp = await _client.DeleteAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);

        var getAfterDelete = await _client.GetAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);
    }

    [Fact]
    public async Task PlaceOrder_And_CancelOrder_Adjust_And_Restore_Inventory()
    {
        var customers = await _client.GetFromJsonAsync<PagedResult<CustomerModel>>(
            "/api/customers?skip=0&take=5&tier=Platinum",
            JsonOptions);
        Assert.NotNull(customers);
        var platinumCustomer = customers.Items[0];

        var products = await _client.GetFromJsonAsync<PagedResult<ProductModel>>(
            "/api/products?skip=0&take=5&sortBy=stock&sortDesc=true",
            JsonOptions);
        Assert.NotNull(products);
        var product = products.Items[0];
        var initialStock = product.StockQuantity;

        var placeOrder = new PlaceOrderCommand(
            platinumCustomer.Id,
            null,
            "Integration test order",
            [new CreateOrderItemRequest(product.Id, 2)]);

        var orderResp = await _client.PostAsJsonAsync("/api/orders", placeOrder, JsonOptions);
        Assert.Equal(HttpStatusCode.Created, orderResp.StatusCode);
        var createdOrder = await orderResp.Content.ReadFromJsonAsync<OrderModel>(JsonOptions);
        Assert.NotNull(createdOrder);
        Assert.Equal(OrderStatus.Pending, createdOrder.Status);
        Assert.True(createdOrder.DiscountAmount > 0); // Platinum 15% discount applied

        // Stock must be decremented by 2
        var afterOrderProduct = await _client.GetFromJsonAsync<ProductModel>($"/api/products/{product.Id}", JsonOptions);
        Assert.NotNull(afterOrderProduct);
        Assert.Equal(initialStock - 2, afterOrderProduct.StockQuantity);

        // Cancelling the order restores stock
        var cancelResp = await _client.PatchAsJsonAsync(
            $"/api/orders/{createdOrder.Id}/status",
            new { NewStatus = OrderStatus.Cancelled },
            JsonOptions);
        Assert.Equal(HttpStatusCode.OK, cancelResp.StatusCode);
        var cancelledOrder = await cancelResp.Content.ReadFromJsonAsync<OrderModel>(JsonOptions);
        Assert.NotNull(cancelledOrder);
        Assert.Equal(OrderStatus.Cancelled, cancelledOrder.Status);

        var afterCancelProduct = await _client.GetFromJsonAsync<ProductModel>($"/api/products/{product.Id}", JsonOptions);
        Assert.NotNull(afterCancelProduct);
        Assert.Equal(initialStock, afterCancelProduct.StockQuantity);
    }
}

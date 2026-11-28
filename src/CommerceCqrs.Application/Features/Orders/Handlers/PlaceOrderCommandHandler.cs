using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Orders.Models;
using CommerceCqrs.Application.Features.Orders.Notifications;
using CommerceCqrs.Application.Features.Products.Notifications;
using CommerceCqrs.Domain.Entities;
using CommerceCqrs.Domain.Enums;
using Mediator;

namespace CommerceCqrs.Application.Features.Orders.Commands;

public sealed class PlaceOrderCommandHandler : ICommandHandler<PlaceOrderCommand, Result<OrderModel>>
{
    private readonly ICustomerWriteRepository _customerRepo;
    private readonly IProductWriteRepository _productRepo;
    private readonly IOrderWriteRepository _orderRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderMapper _mapper;
    private readonly IMediator _mediator;
    private readonly TimeProvider _timeProvider;

    public PlaceOrderCommandHandler(
        ICustomerWriteRepository customerRepo,
        IProductWriteRepository productRepo,
        IOrderWriteRepository orderRepo,
        IUnitOfWork unitOfWork,
        IOrderMapper mapper,
        IMediator mediator,
        TimeProvider timeProvider)
    {
        _customerRepo = customerRepo;
        _productRepo = productRepo;
        _orderRepo = orderRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _mediator = mediator;
        _timeProvider = timeProvider;
    }

    public async ValueTask<Result<OrderModel>> Handle(
        PlaceOrderCommand command,
        CancellationToken cancellationToken)
    {
        var customer = await _customerRepo.GetByIdAsync(command.CustomerId, cancellationToken);
        if (customer is null || !customer.IsActive)
        {
            return Error.NotFound(
                "Customer.NotFound",
                $"Active customer '{command.CustomerId}' was not found.");
        }

        // Consolidate duplicate product IDs cleanly
        var requestedQuantities = command.Items
            .GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

        var products = await _productRepo.GetByIdsAsync(requestedQuantities.Keys, cancellationToken);
        var productMap = products.ToDictionary(p => p.Id);

        foreach (var (productId, qty) in requestedQuantities)
        {
            if (!productMap.TryGetValue(productId, out var product) || !product.IsActive)
            {
                return Error.NotFound("Product.NotFound", $"Active product '{productId}' was not found.");
            }

            if (product.StockQuantity < qty)
            {
                return Error.Conflict(
                    "Product.InsufficientStock",
                    $"Insufficient stock for product '{product.Sku}'. Available: {product.StockQuantity}, requested: {qty}.");
            }
        }

        var now = _timeProvider.GetUtcNow();
        var orderNumber = $"ORD-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var order = new Order
        {
            OrderNumber = orderNumber,
            CustomerId = customer.Id,
            Customer = customer,
            Status = OrderStatus.Pending,
            Currency = "USD",
            Notes = command.Notes,
            ShippingAddress = command.ShippingAddress is not null
                ? _mapper.ToAddress(command.ShippingAddress)
                : customer.ShippingAddress.Clone(),
            OrderedAtUtc = now
        };

        List<ProductStockLowNotification> lowStockAlerts = [with(capacity: requestedQuantities.Count)];

        foreach (var (productId, qty) in requestedQuantities)
        {
            var product = productMap[productId];
            product.AdjustStock(-qty);
            _productRepo.Update(product);

            if (product.IsLowStock)
            {
                lowStockAlerts.Add(new ProductStockLowNotification(
                    product.Id,
                    product.Sku,
                    product.Name,
                    product.StockQuantity,
                    product.ReorderLevel));
            }

            order.Items.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                ProductSku = product.Sku,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = qty,
                LineTotal = decimal.Round(product.Price * qty, 2, MidpointRounding.AwayFromZero)
            });
        }

        order.RecalculateTotals(customer.GetDiscountRate());

        await _orderRepo.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _mediator.Publish(
            new OrderPlacedNotification(order.Id, order.OrderNumber, customer.Id, order.TotalAmount, order.Items.Count),
            cancellationToken);

        foreach (var alert in lowStockAlerts)
        {
            await _mediator.Publish(alert, cancellationToken);
        }

        return _mapper.ToModel(order);
    }
}

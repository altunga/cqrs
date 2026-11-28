using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Orders.Models;
using CommerceCqrs.Domain.Enums;
using Mediator;

namespace CommerceCqrs.Application.Features.Orders.Commands;

public sealed class UpdateOrderStatusCommandHandler : ICommandHandler<UpdateOrderStatusCommand, Result<OrderModel>>
{
    private readonly IOrderWriteRepository _orderRepo;
    private readonly IProductWriteRepository _productRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderMapper _mapper;
    private readonly TimeProvider _timeProvider;

    public UpdateOrderStatusCommandHandler(
        IOrderWriteRepository orderRepo,
        IProductWriteRepository productRepo,
        IUnitOfWork unitOfWork,
        IOrderMapper mapper,
        TimeProvider timeProvider)
    {
        _orderRepo = orderRepo;
        _productRepo = productRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _timeProvider = timeProvider;
    }

    public async ValueTask<Result<OrderModel>> Handle(
        UpdateOrderStatusCommand command,
        CancellationToken cancellationToken)
    {
        var order = await _orderRepo.GetWithItemsByIdAsync(command.Id, cancellationToken);
        if (order is null)
        {
            return Error.NotFound("Order.NotFound", $"Order '{command.Id}' was not found.");
        }

        var previousStatus = order.Status;
        order.TransitionStatus(command.NewStatus, _timeProvider.GetUtcNow());

        // Restore inventory when transitioning into Cancelled from an active status
        if (previousStatus != OrderStatus.Cancelled && command.NewStatus == OrderStatus.Cancelled)
        {
            var productIds = order.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _productRepo.GetByIdsAsync(productIds, cancellationToken);
            var productMap = products.ToDictionary(p => p.Id);

            foreach (var item in order.Items)
            {
                if (productMap.TryGetValue(item.ProductId, out var product))
                {
                    product.AdjustStock(item.Quantity);
                    _productRepo.Update(product);
                }
            }
        }

        _orderRepo.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.ToModel(order);
    }
}

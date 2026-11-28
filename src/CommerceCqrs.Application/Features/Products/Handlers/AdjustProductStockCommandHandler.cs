using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using CommerceCqrs.Application.Features.Products.Notifications;
using Mediator;

namespace CommerceCqrs.Application.Features.Products.Commands;

public sealed class AdjustProductStockCommandHandler : ICommandHandler<AdjustProductStockCommand, Result<ProductModel>>
{
    private readonly IProductWriteRepository _productRepo;
    private readonly ICategoryWriteRepository _categoryRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductMapper _mapper;
    private readonly IMediator _mediator;

    public AdjustProductStockCommandHandler(
        IProductWriteRepository productRepo,
        ICategoryWriteRepository categoryRepo,
        IUnitOfWork unitOfWork,
        IProductMapper mapper,
        IMediator mediator)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _mediator = mediator;
    }

    public async ValueTask<Result<ProductModel>> Handle(
        AdjustProductStockCommand command,
        CancellationToken cancellationToken)
    {
        var entity = await _productRepo.GetByIdAsync(command.Id, cancellationToken);
        if (entity is null)
        {
            return Error.NotFound("Product.NotFound", $"Product '{command.Id}' was not found.");
        }

        entity.AdjustStock(command.QuantityDelta);
        _productRepo.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (entity.IsLowStock)
        {
            await _mediator.Publish(
                new ProductStockLowNotification(
                    entity.Id,
                    entity.Sku,
                    entity.Name,
                    entity.StockQuantity,
                    entity.ReorderLevel),
                cancellationToken);
        }

        var category = await _categoryRepo.GetByIdAsync(entity.CategoryId, cancellationToken);
        if (category is not null)
        {
            entity.Category = category;
        }

        return _mapper.ToModel(entity);
    }
}

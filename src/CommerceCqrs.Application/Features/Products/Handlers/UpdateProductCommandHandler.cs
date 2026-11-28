using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Products.Commands;

public sealed class UpdateProductCommandHandler : ICommandHandler<UpdateProductCommand, Result<ProductModel>>
{
    private readonly IProductWriteRepository _productRepo;
    private readonly ICategoryWriteRepository _categoryRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductMapper _mapper;

    public UpdateProductCommandHandler(
        IProductWriteRepository productRepo,
        ICategoryWriteRepository categoryRepo,
        IUnitOfWork unitOfWork,
        IProductMapper mapper)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async ValueTask<Result<ProductModel>> Handle(
        UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        var entity = await _productRepo.GetByIdAsync(command.Id, cancellationToken);
        if (entity is null)
        {
            return Error.NotFound("Product.NotFound", $"Product '{command.Id}' was not found.");
        }

        var category = await _categoryRepo.GetByIdAsync(command.CategoryId, cancellationToken);
        if (category is null)
        {
            return Error.NotFound("Category.NotFound", $"Category '{command.CategoryId}' was not found.");
        }

        _mapper.ApplyUpdate(command, entity);
        entity.Category = category;

        _productRepo.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.ToModel(entity);
    }
}

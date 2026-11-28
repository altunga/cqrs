using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Products.Commands;

public sealed class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, Result<ProductModel>>
{
    private readonly IProductWriteRepository _productRepo;
    private readonly ICategoryWriteRepository _categoryRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductMapper _mapper;

    public CreateProductCommandHandler(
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
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        if (await _productRepo.ExistsBySkuAsync(command.Sku, null, cancellationToken))
        {
            return Error.Conflict("Product.DuplicateSku", $"A product with SKU '{command.Sku}' already exists.");
        }

        var category = await _categoryRepo.GetByIdAsync(command.CategoryId, cancellationToken);
        if (category is null)
        {
            return Error.NotFound("Category.NotFound", $"Category '{command.CategoryId}' was not found.");
        }

        var entity = _mapper.ToEntity(command);
        entity.Category = category;

        await _productRepo.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.ToModel(entity);
    }
}

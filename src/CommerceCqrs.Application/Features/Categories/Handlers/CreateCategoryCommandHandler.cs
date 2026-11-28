using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Categories.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Categories.Commands;

public sealed class CreateCategoryCommandHandler : ICommandHandler<CreateCategoryCommand, Result<CategoryModel>>
{
    private readonly ICategoryWriteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICategoryMapper _mapper;

    public CreateCategoryCommandHandler(
        ICategoryWriteRepository repository,
        IUnitOfWork unitOfWork,
        ICategoryMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async ValueTask<Result<CategoryModel>> Handle(
        CreateCategoryCommand command,
        CancellationToken cancellationToken)
    {
        if (await _repository.ExistsBySlugAsync(command.Slug, null, cancellationToken))
        {
            return Error.Conflict("Category.DuplicateSlug", $"A category with slug '{command.Slug}' already exists.");
        }

        var entity = _mapper.ToEntity(command);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.ToModel(entity);
    }
}

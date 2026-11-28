using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Categories.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Categories.Commands;

public sealed class UpdateCategoryCommandHandler : ICommandHandler<UpdateCategoryCommand, Result<CategoryModel>>
{
    private readonly ICategoryWriteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICategoryMapper _mapper;

    public UpdateCategoryCommandHandler(
        ICategoryWriteRepository repository,
        IUnitOfWork unitOfWork,
        ICategoryMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async ValueTask<Result<CategoryModel>> Handle(
        UpdateCategoryCommand command,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity is null)
        {
            return Error.NotFound("Category.NotFound", $"Category '{command.Id}' was not found.");
        }

        if (await _repository.ExistsBySlugAsync(command.Slug, command.Id, cancellationToken))
        {
            return Error.Conflict("Category.DuplicateSlug", $"A category with slug '{command.Slug}' already exists.");
        }

        _mapper.ApplyUpdate(command, entity);
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.ToModel(entity);
    }
}

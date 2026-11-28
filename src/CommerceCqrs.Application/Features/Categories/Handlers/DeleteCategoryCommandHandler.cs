using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using Mediator;

namespace CommerceCqrs.Application.Features.Categories.Commands;

public sealed class DeleteCategoryCommandHandler : ICommandHandler<DeleteCategoryCommand, Result>
{
    private readonly ICategoryWriteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public DeleteCategoryCommandHandler(
        ICategoryWriteRepository repository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async ValueTask<Result> Handle(DeleteCategoryCommand command, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure(Error.NotFound("Category.NotFound", $"Category '{command.Id}' was not found."));
        }

        if (await _repository.HasProductsAsync(command.Id, cancellationToken))
        {
            return Result.Failure(Error.Conflict(
                "Category.HasProducts",
                $"Category '{entity.Name}' cannot be deleted because it still has assigned products."));
        }

        entity.MarkDeleted(_timeProvider.GetUtcNow());
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using Mediator;

namespace CommerceCqrs.Application.Features.Products.Commands;

public sealed class DeleteProductCommandHandler : ICommandHandler<DeleteProductCommand, Result>
{
    private readonly IProductWriteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public DeleteProductCommandHandler(
        IProductWriteRepository repository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async ValueTask<Result> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure(Error.NotFound("Product.NotFound", $"Product '{command.Id}' was not found."));
        }

        entity.MarkDeleted(_timeProvider.GetUtcNow());
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

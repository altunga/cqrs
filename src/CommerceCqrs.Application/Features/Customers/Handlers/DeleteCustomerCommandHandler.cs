using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using Mediator;

namespace CommerceCqrs.Application.Features.Customers.Commands;

public sealed class DeleteCustomerCommandHandler : ICommandHandler<DeleteCustomerCommand, Result>
{
    private readonly ICustomerWriteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public DeleteCustomerCommandHandler(
        ICustomerWriteRepository repository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async ValueTask<Result> Handle(DeleteCustomerCommand command, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure(Error.NotFound("Customer.NotFound", $"Customer '{command.Id}' was not found."));
        }

        entity.MarkDeleted(_timeProvider.GetUtcNow());
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

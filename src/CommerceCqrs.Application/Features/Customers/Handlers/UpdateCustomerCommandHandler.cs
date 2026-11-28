using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Customers.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Customers.Commands;

public sealed class UpdateCustomerCommandHandler : ICommandHandler<UpdateCustomerCommand, Result<CustomerModel>>
{
    private readonly ICustomerWriteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICustomerMapper _mapper;

    public UpdateCustomerCommandHandler(
        ICustomerWriteRepository repository,
        IUnitOfWork unitOfWork,
        ICustomerMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async ValueTask<Result<CustomerModel>> Handle(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity is null)
        {
            return Error.NotFound("Customer.NotFound", $"Customer '{command.Id}' was not found.");
        }

        if (await _repository.ExistsByEmailAsync(command.Email, command.Id, cancellationToken))
        {
            return Error.Conflict("Customer.DuplicateEmail", $"A customer with email '{command.Email}' already exists.");
        }

        _mapper.ApplyUpdate(command, entity);
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.ToModel(entity);
    }
}

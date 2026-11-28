using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Customers.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Customers.Commands;

public sealed class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand, Result<CustomerModel>>
{
    private readonly ICustomerWriteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICustomerMapper _mapper;

    public CreateCustomerCommandHandler(
        ICustomerWriteRepository repository,
        IUnitOfWork unitOfWork,
        ICustomerMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async ValueTask<Result<CustomerModel>> Handle(
        CreateCustomerCommand command,
        CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByEmailAsync(command.Email, null, cancellationToken))
        {
            return Error.Conflict("Customer.DuplicateEmail", $"A customer with email '{command.Email}' already exists.");
        }

        var entity = _mapper.ToEntity(command);
        entity.IsActive = true;

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.ToModel(entity);
    }
}

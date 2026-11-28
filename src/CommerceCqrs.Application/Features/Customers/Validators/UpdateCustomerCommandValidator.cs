using CommerceCqrs.Application.Features.Customers.Models;
using FluentValidation;

namespace CommerceCqrs.Application.Features.Customers.Commands;

public sealed class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerCommandValidator(IValidator<AddressModel> addressValidator)
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Tier).IsInEnum();
        RuleFor(x => x.ShippingAddress).NotNull().SetValidator(addressValidator);
    }
}

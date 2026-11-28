using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Application.Features.Orders.Models;
using FluentValidation;

namespace CommerceCqrs.Application.Features.Orders.Commands;

public sealed class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderCommandValidator(
        IValidator<CreateOrderItemRequest> itemValidator,
        IValidator<AddressModel> addressValidator)
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Notes).MaximumLength(500);
        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("Order must contain at least one line item.");
        RuleForEach(x => x.Items).SetValidator(itemValidator);
        RuleFor(x => x.ShippingAddress!)
            .SetValidator(addressValidator)
            .When(x => x.ShippingAddress is not null);
    }
}

using FluentValidation;

namespace PizzaApp.Application.Features.Orders.Commands.CreateOrder;
public class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.OrderItems)
            .NotEmpty().WithMessage("Place atleast one order");
        
        RuleFor(x => x.DeliveringAddress)
            .NotEmpty().WithMessage("Delivering address is required")
            .MaximumLength(200).WithMessage("Delivering address must not exceed 200 characters");

        RuleForEach(x => x.OrderItems).ChildRules(item =>
        {
            item.RuleFor(x => x.MenuItemId)
                .GreaterThan(0)
                .WithMessage("Choose a pizza for the order");

            item.RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0");
        });

    }
}
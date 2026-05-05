using FluentValidation;
using OrderService.Application.Contracts;


namespace OrderService.Application.Validators
{
    public class CreateOrderRequestValidator
    : AbstractValidator<CreateOrderRequest>
    {
        public CreateOrderRequestValidator()
        {
            RuleFor(x => x.CustomerEmail)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.ProductCode)
                .NotEmpty();

            RuleFor(x => x.Quantity)
                .GreaterThan(0);
        }
    }

}

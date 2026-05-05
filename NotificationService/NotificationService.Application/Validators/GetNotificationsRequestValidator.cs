using FluentValidation;
using NotificationService.Application.Contracts;

namespace NotificationService.Application.Validators
{
    public class GetNotificationsRequestValidator
        : AbstractValidator<GetNotificationsRequest>
    {
        public GetNotificationsRequestValidator()
        {
            RuleFor(x => x.OrderId)
                .NotEqual(Guid.Empty)
                .When(x => x.OrderId.HasValue)
                .WithMessage("OrderId cannot be an empty GUID.");
        }
    }
}
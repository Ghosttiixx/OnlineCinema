using FluentValidation;
using OnlineCinema.Application.DTOs;

namespace OnlineCinema.Application.Validators;

public class SubscribeRequestValidator : AbstractValidator<SubscribeRequestDto>
{
    public SubscribeRequestValidator()
    {
        RuleFor(x => x.PlanId).GreaterThan(0).WithMessage("ID тарифу має бути більшим за 0.");
    }
}
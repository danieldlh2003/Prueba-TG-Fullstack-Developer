using FluentValidation;
using ProductionTracking.Application.DTOs.Windows;

namespace ProductionTracking.Application.Validators;

public class CreateWindowsBatchValidator : AbstractValidator<CreateWindowsBatchRequestDto>
{
    public CreateWindowsBatchValidator()
    {
        RuleFor(x => x.Count).GreaterThan(0).LessThanOrEqualTo(500);
    }
}

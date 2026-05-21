using FluentValidation;
using ProductionTracking.Application.DTOs.ProductionOrders;

namespace ProductionTracking.Application.Validators;

public class CreateProductionOrderValidator : AbstractValidator<CreateProductionOrderRequestDto>
{
    public CreateProductionOrderValidator()
    {
        RuleFor(x => x.OrderNumber).NotEmpty().MaximumLength(32);
        RuleFor(x => x.PlannedWindowCount).GreaterThan(0).LessThanOrEqualTo(10000);
        RuleFor(x => x.Description).MaximumLength(256).When(x => x.Description != null);
    }
}

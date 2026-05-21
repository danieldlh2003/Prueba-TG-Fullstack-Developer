using FluentValidation;
using ProductionTracking.Application.DTOs.Windows;
using ProductionTracking.Domain.Enums;

namespace ProductionTracking.Application.Validators;

public class AdvanceStationValidator : AbstractValidator<AdvanceStationRequestDto>
{
    public AdvanceStationValidator()
    {
        RuleFor(x => x.StationCode).NotEmpty()
            .Must(c => c is StationCode.Corte or StationCode.Troquel or StationCode.Ensamble or StationCode.Empaque)
            .WithMessage("Código de estación inválido.");
        RuleFor(x => x.ActionCode).NotEmpty()
            .Must(a => a is MovementAction.StationStarted or MovementAction.StationCompleted);
        RuleFor(x => x.Notes).MaximumLength(500).When(x => x.Notes != null);
    }
}

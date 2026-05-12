using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateAvailabilityStatusValidator : AbstractValidator<UpdateAvailabilityStatusCommand>
{
    public UpdateAvailabilityStatusValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAvailabilityStatusValidator : AbstractValidator<CreateAvailabilityStatusCommand>
{
    public CreateAvailabilityStatusValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

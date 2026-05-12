using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCheckInStatusValidator : AbstractValidator<CreateCheckInStatusCommand>
{
    public CreateCheckInStatusValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

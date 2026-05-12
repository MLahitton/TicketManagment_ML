using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateFlightRoleValidator : AbstractValidator<CreateFlightRoleCommand>
{
    public CreateFlightRoleValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

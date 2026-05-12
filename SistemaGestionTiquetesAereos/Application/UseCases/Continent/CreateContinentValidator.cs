using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateContinentValidator : AbstractValidator<CreateContinentCommand>
{
    public CreateContinentValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

    }
}

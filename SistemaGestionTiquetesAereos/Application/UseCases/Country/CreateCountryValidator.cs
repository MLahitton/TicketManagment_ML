using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCountryValidator : AbstractValidator<CreateCountryCommand>
{
    public CreateCountryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

        RuleFor(x => x.ContinentId)
            .NotEmpty();

    }
}

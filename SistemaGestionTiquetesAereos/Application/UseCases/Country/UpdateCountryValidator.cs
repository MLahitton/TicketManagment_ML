using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateCountryValidator : AbstractValidator<UpdateCountryCommand>
{
    public UpdateCountryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

        RuleFor(x => x.ContinentId)
            .NotEmpty();

    }
}

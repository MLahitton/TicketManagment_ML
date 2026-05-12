using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateRegionValidator : AbstractValidator<CreateRegionCommand>
{
    public CreateRegionValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

        RuleFor(x => x.CountryId)
            .NotEmpty();

    }
}

using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCityValidator : AbstractValidator<CreateCityCommand>
{
    public CreateCityValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

        RuleFor(x => x.RegionId)
            .NotEmpty();

    }
}

using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateCityValidator : AbstractValidator<UpdateCityCommand>
{
    public UpdateCityValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

        RuleFor(x => x.RegionId)
            .NotEmpty();

    }
}

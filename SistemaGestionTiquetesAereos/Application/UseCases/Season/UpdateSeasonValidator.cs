using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateSeasonValidator : AbstractValidator<UpdateSeasonCommand>
{
    public UpdateSeasonValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

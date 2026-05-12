using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateSeasonValidator : AbstractValidator<CreateSeasonCommand>
{
    public CreateSeasonValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

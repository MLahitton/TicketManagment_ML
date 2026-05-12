using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateSeatLocationTypeValidator : AbstractValidator<CreateSeatLocationTypeCommand>
{
    public CreateSeatLocationTypeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

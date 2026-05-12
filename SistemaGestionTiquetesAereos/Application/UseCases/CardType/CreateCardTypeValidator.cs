using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCardTypeValidator : AbstractValidator<CreateCardTypeCommand>
{
    public CreateCardTypeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

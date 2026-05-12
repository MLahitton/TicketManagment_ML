using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCabinTypeValidator : AbstractValidator<CreateCabinTypeCommand>
{
    public CreateCabinTypeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

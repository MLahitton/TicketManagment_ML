using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCardIssuerValidator : AbstractValidator<CreateCardIssuerCommand>
{
    public CreateCardIssuerValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(100);

    }
}

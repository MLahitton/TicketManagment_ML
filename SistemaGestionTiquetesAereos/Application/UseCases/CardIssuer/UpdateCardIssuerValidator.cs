using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateCardIssuerValidator : AbstractValidator<UpdateCardIssuerCommand>
{
    public UpdateCardIssuerValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(100);

    }
}

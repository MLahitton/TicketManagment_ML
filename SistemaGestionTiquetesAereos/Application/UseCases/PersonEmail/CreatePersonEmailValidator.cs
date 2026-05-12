using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePersonEmailValidator : AbstractValidator<CreatePersonEmailCommand>
{
    public CreatePersonEmailValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty();

        RuleFor(x => x.Email)
            .MaximumLength(150);

        RuleFor(x => x.PersonId)
            .NotEmpty();

        RuleFor(x => x.EmailDomainId)
            .NotEmpty();

    }
}

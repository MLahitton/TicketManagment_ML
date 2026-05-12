using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePersonPhoneValidator : AbstractValidator<CreatePersonPhoneCommand>
{
    public CreatePersonPhoneValidator()
    {
        RuleFor(x => x.Number)
            .NotEmpty();

        RuleFor(x => x.Number)
            .MaximumLength(25);

        RuleFor(x => x.PersonId)
            .NotEmpty();

        RuleFor(x => x.PhoneCodeId)
            .NotEmpty();

    }
}

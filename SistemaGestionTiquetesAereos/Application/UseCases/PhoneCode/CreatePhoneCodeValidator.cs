using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePhoneCodeValidator : AbstractValidator<CreatePhoneCodeCommand>
{
    public CreatePhoneCodeValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty();

        RuleFor(x => x.Code)
            .MaximumLength(10);

    }
}

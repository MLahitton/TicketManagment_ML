using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePhoneCodeValidator : AbstractValidator<UpdatePhoneCodeCommand>
{
    public UpdatePhoneCodeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Code)
            .NotEmpty();

        RuleFor(x => x.Code)
            .MaximumLength(10);

    }
}

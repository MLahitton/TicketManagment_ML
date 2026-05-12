using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateSessionValidator : AbstractValidator<CreateSessionCommand>
{
    public CreateSessionValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Token)
            .NotEmpty();

        RuleFor(x => x.Token)
            .MaximumLength(200);

        RuleFor(x => x.ExpiresAt)
            .NotEmpty();

        RuleFor(x => x.Status)
            .GreaterThan(0);

    }
}

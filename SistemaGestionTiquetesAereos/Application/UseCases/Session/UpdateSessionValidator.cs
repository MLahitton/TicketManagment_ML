using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateSessionValidator : AbstractValidator<UpdateSessionCommand>
{
    public UpdateSessionValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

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

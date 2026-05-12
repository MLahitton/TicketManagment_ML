using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateCheckInStatusValidator : AbstractValidator<UpdateCheckInStatusCommand>
{
    public UpdateCheckInStatusValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

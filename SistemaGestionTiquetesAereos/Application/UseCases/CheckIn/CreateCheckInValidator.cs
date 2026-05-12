using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCheckInValidator : AbstractValidator<CreateCheckInCommand>
{
    public CreateCheckInValidator()
    {
        RuleFor(x => x.TicketId)
            .NotEmpty();

        RuleFor(x => x.CheckInStatusId)
            .NotEmpty();

        RuleFor(x => x.CheckedInAt)
            .NotEmpty();

    }
}

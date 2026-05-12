using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateCheckInValidator : AbstractValidator<UpdateCheckInCommand>
{
    public UpdateCheckInValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.TicketId)
            .NotEmpty();

        RuleFor(x => x.CheckInStatusId)
            .NotEmpty();

        RuleFor(x => x.CheckedInAt)
            .NotEmpty();

    }
}

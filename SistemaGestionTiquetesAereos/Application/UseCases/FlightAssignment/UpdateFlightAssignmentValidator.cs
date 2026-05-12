using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateFlightAssignmentValidator : AbstractValidator<UpdateFlightAssignmentCommand>
{
    public UpdateFlightAssignmentValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.FlightId)
            .NotEmpty();

        RuleFor(x => x.StaffId)
            .NotEmpty();

        RuleFor(x => x.FlightRoleId)
            .NotEmpty();

    }
}

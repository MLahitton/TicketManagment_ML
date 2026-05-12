using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateFlightAssignmentValidator : AbstractValidator<CreateFlightAssignmentCommand>
{
    public CreateFlightAssignmentValidator()
    {
        RuleFor(x => x.FlightId)
            .NotEmpty();

        RuleFor(x => x.StaffId)
            .NotEmpty();

        RuleFor(x => x.FlightRoleId)
            .NotEmpty();

    }
}

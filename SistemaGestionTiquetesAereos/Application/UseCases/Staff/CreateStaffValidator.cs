using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateStaffValidator : AbstractValidator<CreateStaffCommand>
{
    public CreateStaffValidator()
    {
        RuleFor(x => x.PersonId)
            .NotEmpty();

        RuleFor(x => x.StaffPositionId)
            .NotEmpty();

        RuleFor(x => x.AirlineId)
            .NotEmpty();

    }
}

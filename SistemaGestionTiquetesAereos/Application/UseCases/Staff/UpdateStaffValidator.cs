using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateStaffValidator : AbstractValidator<UpdateStaffCommand>
{
    public UpdateStaffValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.PersonId)
            .NotEmpty();

        RuleFor(x => x.StaffPositionId)
            .NotEmpty();

        RuleFor(x => x.AirlineId)
            .NotEmpty();

    }
}

using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateStaffPositionValidator : AbstractValidator<UpdateStaffPositionCommand>
{
    public UpdateStaffPositionValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(100);

    }
}

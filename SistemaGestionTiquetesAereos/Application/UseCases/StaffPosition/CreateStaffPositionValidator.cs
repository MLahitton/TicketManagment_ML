using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateStaffPositionValidator : AbstractValidator<CreateStaffPositionCommand>
{
    public CreateStaffPositionValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(100);

    }
}

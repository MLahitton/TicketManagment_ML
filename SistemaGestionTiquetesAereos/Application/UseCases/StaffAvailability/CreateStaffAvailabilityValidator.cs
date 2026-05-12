using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateStaffAvailabilityValidator : AbstractValidator<CreateStaffAvailabilityCommand>
{
    public CreateStaffAvailabilityValidator()
    {
        RuleFor(x => x.StaffId)
            .NotEmpty();

        RuleFor(x => x.AvailabilityStatusId)
            .NotEmpty();

        RuleFor(x => x.AvailableFrom)
            .NotEmpty();

    }
}

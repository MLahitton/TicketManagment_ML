using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateStaffAvailabilityValidator : AbstractValidator<UpdateStaffAvailabilityCommand>
{
    public UpdateStaffAvailabilityValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.StaffId)
            .NotEmpty();

        RuleFor(x => x.AvailabilityStatusId)
            .NotEmpty();

        RuleFor(x => x.AvailableFrom)
            .NotEmpty();

    }
}

using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateRoadTypeValidator : AbstractValidator<UpdateRoadTypeCommand>
{
    public UpdateRoadTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

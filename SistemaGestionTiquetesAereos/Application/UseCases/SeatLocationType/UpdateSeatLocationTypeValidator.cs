using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateSeatLocationTypeValidator : AbstractValidator<UpdateSeatLocationTypeCommand>
{
    public UpdateSeatLocationTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

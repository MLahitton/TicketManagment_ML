using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateCabinTypeValidator : AbstractValidator<UpdateCabinTypeCommand>
{
    public UpdateCabinTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

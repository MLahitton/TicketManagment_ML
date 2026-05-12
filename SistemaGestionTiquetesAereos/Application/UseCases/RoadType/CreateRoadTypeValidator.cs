using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateRoadTypeValidator : AbstractValidator<CreateRoadTypeCommand>
{
    public CreateRoadTypeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

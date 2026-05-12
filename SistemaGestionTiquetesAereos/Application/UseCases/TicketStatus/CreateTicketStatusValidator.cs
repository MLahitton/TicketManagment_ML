using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateTicketStatusValidator : AbstractValidator<CreateTicketStatusCommand>
{
    public CreateTicketStatusValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

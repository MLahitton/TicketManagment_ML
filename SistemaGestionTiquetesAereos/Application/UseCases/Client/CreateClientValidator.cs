using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateClientValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientValidator()
    {
        RuleFor(x => x.PersonId)
            .NotEmpty();

    }
}

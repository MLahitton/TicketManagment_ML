using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateClientValidator : AbstractValidator<UpdateClientCommand>
{
    public UpdateClientValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.PersonId)
            .NotEmpty();

    }
}

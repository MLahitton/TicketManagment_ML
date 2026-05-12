using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateCardTypeValidator : AbstractValidator<UpdateCardTypeCommand>
{
    public UpdateCardTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

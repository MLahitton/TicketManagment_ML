using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePersonValidator : AbstractValidator<CreatePersonCommand>
{
    public CreatePersonValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty();

        RuleFor(x => x.FirstName)
            .MaximumLength(80);

        RuleFor(x => x.LastName)
            .NotEmpty();

        RuleFor(x => x.LastName)
            .MaximumLength(80);

        RuleFor(x => x.DocumentNumber)
            .NotEmpty();

        RuleFor(x => x.DocumentNumber)
            .MaximumLength(30);

        RuleFor(x => x.DocumentTypeId)
            .NotEmpty();

    }
}

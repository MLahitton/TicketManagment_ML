using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePersonValidator : AbstractValidator<UpdatePersonCommand>
{
    public UpdatePersonValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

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

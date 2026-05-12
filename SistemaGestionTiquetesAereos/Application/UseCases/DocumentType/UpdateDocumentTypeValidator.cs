using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateDocumentTypeValidator : AbstractValidator<UpdateDocumentTypeCommand>
{
    public UpdateDocumentTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}

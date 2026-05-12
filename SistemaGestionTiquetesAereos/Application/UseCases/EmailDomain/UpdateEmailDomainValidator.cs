using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateEmailDomainValidator : AbstractValidator<UpdateEmailDomainCommand>
{
    public UpdateEmailDomainValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

    }
}

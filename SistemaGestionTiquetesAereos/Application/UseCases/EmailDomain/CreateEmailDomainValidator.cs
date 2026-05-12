using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateEmailDomainValidator : AbstractValidator<CreateEmailDomainCommand>
{
    public CreateEmailDomainValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

    }
}

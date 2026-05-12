using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateFareValidator : AbstractValidator<CreateFareCommand>
{
    public CreateFareValidator()
    {
        RuleFor(x => x.FlightId)
            .NotEmpty();

        RuleFor(x => x.CabinTypeId)
            .NotEmpty();

        RuleFor(x => x.BasePrice)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Currency)
            .NotEmpty();

        RuleFor(x => x.Currency)
            .MaximumLength(3);

    }
}

using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateAddressValidator : AbstractValidator<UpdateAddressCommand>
{
    public UpdateAddressValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Line1)
            .NotEmpty();

        RuleFor(x => x.Line1)
            .MaximumLength(200);

        RuleFor(x => x.PostalCode)
            .MaximumLength(20);

        RuleFor(x => x.CityId)
            .NotEmpty();

        RuleFor(x => x.RoadTypeId)
            .NotEmpty();

    }
}

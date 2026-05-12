using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateUserValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.PersonId)
            .NotEmpty();

        RuleFor(x => x.UserName)
            .NotEmpty();

        RuleFor(x => x.UserName)
            .MaximumLength(80);

        RuleFor(x => x.PasswordHash)
            .NotEmpty();

        RuleFor(x => x.PasswordHash)
            .MaximumLength(200);

        RuleFor(x => x.RoleId)
            .NotEmpty();

    }
}

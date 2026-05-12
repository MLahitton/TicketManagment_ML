using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateRolePermissionValidator : AbstractValidator<CreateRolePermissionCommand>
{
    public CreateRolePermissionValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty();

        RuleFor(x => x.PermissionId)
            .NotEmpty();

    }
}

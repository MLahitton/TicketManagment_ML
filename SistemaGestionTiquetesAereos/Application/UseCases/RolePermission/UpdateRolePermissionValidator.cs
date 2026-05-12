using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateRolePermissionValidator : AbstractValidator<UpdateRolePermissionCommand>
{
    public UpdateRolePermissionValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.RoleId)
            .NotEmpty();

        RuleFor(x => x.PermissionId)
            .NotEmpty();

    }
}

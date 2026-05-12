using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class RolePermission : BaseEntity
{
    public Guid RoleId { get; private set; }
    public Guid PermissionId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private RolePermission()
    {
    }

    public RolePermission(Guid roleId, Guid permissionId)
    {
        if (roleId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RoleId cannot be empty.");
        }

        if (permissionId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PermissionId cannot be empty.");
        }
        RoleId = roleId;
        PermissionId = permissionId;
    }

    public void Update(Guid roleId, Guid permissionId)
    {
        if (roleId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RoleId cannot be empty.");
        }

        if (permissionId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PermissionId cannot be empty.");
        }
        RoleId = roleId;
        PermissionId = permissionId;
        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }


}

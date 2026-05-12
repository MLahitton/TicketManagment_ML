using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class User : BaseEntity
{
    public Guid PersonId { get; private set; }
    public string UserName { get; private set; }
    public string PasswordHash { get; private set; }
    public Guid RoleId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private User()
    {
    }

    public User(Guid personId, string userName, string passwordHash, Guid roleId)
    {
        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new InvalidDomainStateException("UserName is required.");
        }
        if ((userName ?? string.Empty).Trim().Length > 80)
        {
            throw new InvalidDomainStateException("UserName length cannot exceed 80.");
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new InvalidDomainStateException("PasswordHash is required.");
        }
        if ((passwordHash ?? string.Empty).Trim().Length > 200)
        {
            throw new InvalidDomainStateException("PasswordHash length cannot exceed 200.");
        }

        if (roleId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RoleId cannot be empty.");
        }
        PersonId = personId;
        UserName = NormalizeUserName(userName);
        PasswordHash = NormalizePasswordHash(passwordHash);
        RoleId = roleId;
    }

    public void Update(Guid personId, string userName, string passwordHash, Guid roleId)
    {
        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new InvalidDomainStateException("UserName is required.");
        }
        if ((userName ?? string.Empty).Trim().Length > 80)
        {
            throw new InvalidDomainStateException("UserName length cannot exceed 80.");
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new InvalidDomainStateException("PasswordHash is required.");
        }
        if ((passwordHash ?? string.Empty).Trim().Length > 200)
        {
            throw new InvalidDomainStateException("PasswordHash length cannot exceed 200.");
        }

        if (roleId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RoleId cannot be empty.");
        }
        PersonId = personId;
        UserName = NormalizeUserName(userName);
        PasswordHash = NormalizePasswordHash(passwordHash);
        RoleId = roleId;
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

    private static string NormalizeUserName(string value)
    {
        return value.Trim().ToUpperInvariant();
    }

    private static string NormalizePasswordHash(string value)
    {
        return value.Trim();
    }
}

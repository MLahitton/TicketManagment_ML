using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class PersonEmail : BaseEntity
{
    public string Email { get; private set; }
    public Guid PersonId { get; private set; }
    public Guid EmailDomainId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private PersonEmail()
    {
    }

    public PersonEmail(string email, Guid personId, Guid emailDomainId)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidDomainStateException("Email is required.");
        }
        if ((email ?? string.Empty).Trim().Length > 150)
        {
            throw new InvalidDomainStateException("Email length cannot exceed 150.");
        }

        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }

        if (emailDomainId == Guid.Empty)
        {
            throw new InvalidDomainStateException("EmailDomainId cannot be empty.");
        }
        Email = NormalizeEmail(email);
        PersonId = personId;
        EmailDomainId = emailDomainId;
    }

    public void Update(string email, Guid personId, Guid emailDomainId)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidDomainStateException("Email is required.");
        }
        if ((email ?? string.Empty).Trim().Length > 150)
        {
            throw new InvalidDomainStateException("Email length cannot exceed 150.");
        }

        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }

        if (emailDomainId == Guid.Empty)
        {
            throw new InvalidDomainStateException("EmailDomainId cannot be empty.");
        }
        Email = NormalizeEmail(email);
        PersonId = personId;
        EmailDomainId = emailDomainId;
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

    private static string NormalizeEmail(string value)
    {
        return value.Trim().ToLowerInvariant();
    }
}

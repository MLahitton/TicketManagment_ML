using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Session : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Token { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public int Status { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Session()
    {
    }

    public Session(Guid userId, string token, DateTime expiresAt, int status)
    {
        if (userId == Guid.Empty)
        {
            throw new InvalidDomainStateException("UserId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidDomainStateException("Token is required.");
        }
        if ((token ?? string.Empty).Trim().Length > 200)
        {
            throw new InvalidDomainStateException("Token length cannot exceed 200.");
        }

        if (expiresAt == default)
        {
            throw new InvalidDomainStateException("ExpiresAt is required.");
        }

        if (status <= 0)
        {
            throw new InvalidDomainStateException("Status must be greater than zero.");
        }
        UserId = userId;
        Token = NormalizeToken(token);
        ExpiresAt = expiresAt;
        Status = status;
    }

    public void Update(Guid userId, string token, DateTime expiresAt, int status)
    {
        if (userId == Guid.Empty)
        {
            throw new InvalidDomainStateException("UserId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidDomainStateException("Token is required.");
        }
        if ((token ?? string.Empty).Trim().Length > 200)
        {
            throw new InvalidDomainStateException("Token length cannot exceed 200.");
        }

        if (expiresAt == default)
        {
            throw new InvalidDomainStateException("ExpiresAt is required.");
        }

        if (status <= 0)
        {
            throw new InvalidDomainStateException("Status must be greater than zero.");
        }
        UserId = userId;
        Token = NormalizeToken(token);
        ExpiresAt = expiresAt;
        Status = status;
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

    private static string NormalizeToken(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}

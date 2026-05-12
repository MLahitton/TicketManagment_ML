using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class PhoneCode : BaseEntity
{
    public string Code { get; private set; }
    public bool IsActive { get; private set; } = true;

    private PhoneCode()
    {
    }

    public PhoneCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new InvalidDomainStateException("Code is required.");
        }
        if ((code ?? string.Empty).Trim().Length > 10)
        {
            throw new InvalidDomainStateException("Code length cannot exceed 10.");
        }
        Code = NormalizeCode(code);
    }

    public void Update(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new InvalidDomainStateException("Code is required.");
        }
        if ((code ?? string.Empty).Trim().Length > 10)
        {
            throw new InvalidDomainStateException("Code length cannot exceed 10.");
        }
        Code = NormalizeCode(code);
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

    private static string NormalizeCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}

using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class PersonPhone : BaseEntity
{
    public string Number { get; private set; }
    public Guid PersonId { get; private set; }
    public Guid PhoneCodeId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private PersonPhone()
    {
    }

    public PersonPhone(string number, Guid personId, Guid phoneCodeId)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            throw new InvalidDomainStateException("Number is required.");
        }
        if ((number ?? string.Empty).Trim().Length > 25)
        {
            throw new InvalidDomainStateException("Number length cannot exceed 25.");
        }

        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }

        if (phoneCodeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PhoneCodeId cannot be empty.");
        }
        Number = NormalizeNumber(number);
        PersonId = personId;
        PhoneCodeId = phoneCodeId;
    }

    public void Update(string number, Guid personId, Guid phoneCodeId)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            throw new InvalidDomainStateException("Number is required.");
        }
        if ((number ?? string.Empty).Trim().Length > 25)
        {
            throw new InvalidDomainStateException("Number length cannot exceed 25.");
        }

        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }

        if (phoneCodeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PhoneCodeId cannot be empty.");
        }
        Number = NormalizeNumber(number);
        PersonId = personId;
        PhoneCodeId = phoneCodeId;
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

    private static string NormalizeNumber(string value)
    {
        return value.Trim();
    }
}

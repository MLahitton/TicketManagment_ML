using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Person : BaseEntity
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string DocumentNumber { get; private set; }
    public Guid DocumentTypeId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Person()
    {
    }

    public Person(string firstName, string lastName, string documentNumber, Guid documentTypeId)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new InvalidDomainStateException("FirstName is required.");
        }
        if ((firstName ?? string.Empty).Trim().Length > 80)
        {
            throw new InvalidDomainStateException("FirstName length cannot exceed 80.");
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new InvalidDomainStateException("LastName is required.");
        }
        if ((lastName ?? string.Empty).Trim().Length > 80)
        {
            throw new InvalidDomainStateException("LastName length cannot exceed 80.");
        }

        if (string.IsNullOrWhiteSpace(documentNumber))
        {
            throw new InvalidDomainStateException("DocumentNumber is required.");
        }
        if ((documentNumber ?? string.Empty).Trim().Length > 30)
        {
            throw new InvalidDomainStateException("DocumentNumber length cannot exceed 30.");
        }

        if (documentTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("DocumentTypeId cannot be empty.");
        }
        FirstName = NormalizeFirstName(firstName);
        LastName = NormalizeLastName(lastName);
        DocumentNumber = NormalizeDocumentNumber(documentNumber);
        DocumentTypeId = documentTypeId;
    }

    public void Update(string firstName, string lastName, string documentNumber, Guid documentTypeId)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new InvalidDomainStateException("FirstName is required.");
        }
        if ((firstName ?? string.Empty).Trim().Length > 80)
        {
            throw new InvalidDomainStateException("FirstName length cannot exceed 80.");
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new InvalidDomainStateException("LastName is required.");
        }
        if ((lastName ?? string.Empty).Trim().Length > 80)
        {
            throw new InvalidDomainStateException("LastName length cannot exceed 80.");
        }

        if (string.IsNullOrWhiteSpace(documentNumber))
        {
            throw new InvalidDomainStateException("DocumentNumber is required.");
        }
        if ((documentNumber ?? string.Empty).Trim().Length > 30)
        {
            throw new InvalidDomainStateException("DocumentNumber length cannot exceed 30.");
        }

        if (documentTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("DocumentTypeId cannot be empty.");
        }
        FirstName = NormalizeFirstName(firstName);
        LastName = NormalizeLastName(lastName);
        DocumentNumber = NormalizeDocumentNumber(documentNumber);
        DocumentTypeId = documentTypeId;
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

    private static string NormalizeFirstName(string value)
    {
        return value.Trim();
    }

    private static string NormalizeLastName(string value)
    {
        return value.Trim();
    }

    private static string NormalizeDocumentNumber(string value)
    {
        return value.Trim();
    }
}

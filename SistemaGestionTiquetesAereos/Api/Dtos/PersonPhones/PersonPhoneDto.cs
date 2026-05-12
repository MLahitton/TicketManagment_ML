namespace AirlineTicketSystem.Api.Dtos.PersonPhones;

public sealed record PersonPhoneDto(Guid Id, string Number, Guid PersonId, Guid PhoneCodeId, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);

namespace AirlineTicketSystem.Api.Dtos.PersonPhones;

public sealed record UpdatePersonPhoneRequest(string Number, Guid PersonId, Guid PhoneCodeId, bool IsActive);

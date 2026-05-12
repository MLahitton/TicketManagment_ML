namespace AirlineTicketSystem.Api.Dtos.PersonPhones;

public sealed record CreatePersonPhoneRequest(string Number, Guid PersonId, Guid PhoneCodeId);

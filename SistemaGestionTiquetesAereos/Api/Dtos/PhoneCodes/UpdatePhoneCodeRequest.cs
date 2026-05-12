namespace AirlineTicketSystem.Api.Dtos.PhoneCodes;

public sealed record UpdatePhoneCodeRequest(string Code, bool IsActive);

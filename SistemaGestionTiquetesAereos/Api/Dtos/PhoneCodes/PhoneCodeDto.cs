namespace AirlineTicketSystem.Api.Dtos.PhoneCodes;

public sealed record PhoneCodeDto(Guid Id, string Code, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);

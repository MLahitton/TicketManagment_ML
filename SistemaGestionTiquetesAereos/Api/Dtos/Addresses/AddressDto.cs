namespace AirlineTicketSystem.Api.Dtos.Addresses;

public sealed record AddressDto(Guid Id, string Line1, string PostalCode, Guid CityId, Guid RoadTypeId, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);

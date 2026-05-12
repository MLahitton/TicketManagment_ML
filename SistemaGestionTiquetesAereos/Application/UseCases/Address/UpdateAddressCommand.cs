using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateAddressCommand(Guid Id, string Line1, string PostalCode, Guid CityId, Guid RoadTypeId, bool IsActive) : IRequest<bool>;

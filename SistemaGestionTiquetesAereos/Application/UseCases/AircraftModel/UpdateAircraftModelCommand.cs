using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateAircraftModelCommand(Guid Id, string Name, Guid AircraftManufacturerId, bool IsActive) : IRequest<bool>;

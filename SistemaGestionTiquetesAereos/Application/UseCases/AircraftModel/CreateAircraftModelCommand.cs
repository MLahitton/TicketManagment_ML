using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateAircraftModelCommand(string Name, Guid AircraftManufacturerId) : IRequest<Guid>;

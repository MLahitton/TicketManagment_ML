using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateAircraftManufacturerCommand(string Name) : IRequest<Guid>;

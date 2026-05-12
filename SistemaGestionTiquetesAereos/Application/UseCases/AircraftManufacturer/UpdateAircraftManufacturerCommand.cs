using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateAircraftManufacturerCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;

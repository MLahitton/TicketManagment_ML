using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteAircraftManufacturerCommand(Guid Id) : IRequest<bool>;

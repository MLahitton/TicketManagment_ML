using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteAircraftModelCommand(Guid Id) : IRequest<bool>;

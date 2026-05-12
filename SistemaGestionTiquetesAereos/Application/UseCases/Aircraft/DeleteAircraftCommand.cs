using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteAircraftCommand(Guid Id) : IRequest<bool>;

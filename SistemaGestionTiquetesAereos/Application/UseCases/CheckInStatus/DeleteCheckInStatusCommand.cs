using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteCheckInStatusCommand(Guid Id) : IRequest<bool>;

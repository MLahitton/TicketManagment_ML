using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteCheckInCommand(Guid Id) : IRequest<bool>;

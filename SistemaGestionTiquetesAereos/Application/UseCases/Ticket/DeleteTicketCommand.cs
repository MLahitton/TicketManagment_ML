using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteTicketCommand(Guid Id) : IRequest<bool>;

using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteSessionCommand(Guid Id) : IRequest<bool>;

using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteClientCommand(Guid Id) : IRequest<bool>;

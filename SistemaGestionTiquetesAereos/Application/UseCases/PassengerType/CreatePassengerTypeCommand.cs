using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreatePassengerTypeCommand(string Name) : IRequest<Guid>;

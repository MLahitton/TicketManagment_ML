using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateReservationStatusCommand(string Name) : IRequest<Guid>;

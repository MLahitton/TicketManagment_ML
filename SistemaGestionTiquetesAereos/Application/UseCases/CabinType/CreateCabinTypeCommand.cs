using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateCabinTypeCommand(string Name) : IRequest<Guid>;

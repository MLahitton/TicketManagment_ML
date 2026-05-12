using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteRegionCommand(Guid Id) : IRequest<bool>;

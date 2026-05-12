using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteRoadTypeCommand(Guid Id) : IRequest<bool>;

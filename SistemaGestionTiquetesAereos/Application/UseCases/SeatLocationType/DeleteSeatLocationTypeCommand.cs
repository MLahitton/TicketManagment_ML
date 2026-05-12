using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteSeatLocationTypeCommand(Guid Id) : IRequest<bool>;

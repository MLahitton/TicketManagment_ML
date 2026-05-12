using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteCabinTypeCommand(Guid Id) : IRequest<bool>;

using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateCabinTypeCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;

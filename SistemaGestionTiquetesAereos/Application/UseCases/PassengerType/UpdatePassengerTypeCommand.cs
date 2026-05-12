using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdatePassengerTypeCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;

using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateContinentCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;

using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateAirlineCommand(Guid Id, string Name, string IataCode, bool IsActive) : IRequest<bool>;

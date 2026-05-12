using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateCountryCommand(Guid Id, string Name, Guid ContinentId, bool IsActive) : IRequest<bool>;

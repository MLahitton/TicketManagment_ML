using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateCardTypeCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;

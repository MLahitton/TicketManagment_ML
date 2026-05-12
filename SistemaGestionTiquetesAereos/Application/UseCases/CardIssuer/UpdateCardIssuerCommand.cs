using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateCardIssuerCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;

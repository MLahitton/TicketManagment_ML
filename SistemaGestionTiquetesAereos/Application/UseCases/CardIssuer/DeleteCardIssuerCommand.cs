using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteCardIssuerCommand(Guid Id) : IRequest<bool>;

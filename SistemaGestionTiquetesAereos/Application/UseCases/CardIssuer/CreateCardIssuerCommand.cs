using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateCardIssuerCommand(string Name) : IRequest<Guid>;

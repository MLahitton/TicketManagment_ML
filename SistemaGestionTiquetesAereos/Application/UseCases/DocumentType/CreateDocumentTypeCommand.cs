using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateDocumentTypeCommand(string Name) : IRequest<Guid>;

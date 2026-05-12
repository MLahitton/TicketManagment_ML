using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateDocumentTypeCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;

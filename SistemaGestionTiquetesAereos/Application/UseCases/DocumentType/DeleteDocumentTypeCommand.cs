using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteDocumentTypeCommand(Guid Id) : IRequest<bool>;

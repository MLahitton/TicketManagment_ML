using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteCardTypeCommand(Guid Id) : IRequest<bool>;

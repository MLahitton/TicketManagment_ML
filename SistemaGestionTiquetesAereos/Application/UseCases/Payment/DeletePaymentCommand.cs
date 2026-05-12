using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeletePaymentCommand(Guid Id) : IRequest<bool>;

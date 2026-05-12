using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteInvoiceCommand(Guid Id) : IRequest<bool>;

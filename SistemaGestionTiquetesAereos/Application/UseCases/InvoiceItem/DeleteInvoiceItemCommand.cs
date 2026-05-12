using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteInvoiceItemCommand(Guid Id) : IRequest<bool>;

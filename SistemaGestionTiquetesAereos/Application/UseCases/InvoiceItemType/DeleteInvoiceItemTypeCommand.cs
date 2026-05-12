using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteInvoiceItemTypeCommand(Guid Id) : IRequest<bool>;

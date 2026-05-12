using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateInvoiceItemCommand(Guid InvoiceId, Guid InvoiceItemTypeId, string Description, decimal Amount) : IRequest<Guid>;

using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateInvoiceItemTypeCommand(string Name) : IRequest<Guid>;

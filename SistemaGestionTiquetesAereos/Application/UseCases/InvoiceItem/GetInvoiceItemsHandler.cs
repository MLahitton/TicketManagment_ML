using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetInvoiceItemsHandler : IRequestHandler<GetInvoiceItemsQuery, IReadOnlyList<InvoiceItem>>
{
    private readonly IInvoiceItem _repository;

    public GetInvoiceItemsHandler(IInvoiceItem repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<InvoiceItem>> Handle(GetInvoiceItemsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

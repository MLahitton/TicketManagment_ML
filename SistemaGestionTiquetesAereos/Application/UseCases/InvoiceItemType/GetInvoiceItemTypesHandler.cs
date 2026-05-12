using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetInvoiceItemTypesHandler : IRequestHandler<GetInvoiceItemTypesQuery, IReadOnlyList<InvoiceItemType>>
{
    private readonly IInvoiceItemType _repository;

    public GetInvoiceItemTypesHandler(IInvoiceItemType repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<InvoiceItemType>> Handle(GetInvoiceItemTypesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

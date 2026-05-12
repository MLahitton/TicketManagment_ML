using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetInvoicesHandler : IRequestHandler<GetInvoicesQuery, IReadOnlyList<Invoice>>
{
    private readonly IInvoice _repository;

    public GetInvoicesHandler(IInvoice repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Invoice>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPaymentsHandler : IRequestHandler<GetPaymentsQuery, IReadOnlyList<Payment>>
{
    private readonly IPayment _repository;

    public GetPaymentsHandler(IPayment repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Payment>> Handle(GetPaymentsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

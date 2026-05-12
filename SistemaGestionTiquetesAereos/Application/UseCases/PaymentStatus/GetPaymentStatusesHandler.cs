using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPaymentStatusesHandler : IRequestHandler<GetPaymentStatusesQuery, IReadOnlyList<PaymentStatus>>
{
    private readonly IPaymentStatus _repository;

    public GetPaymentStatusesHandler(IPaymentStatus repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<PaymentStatus>> Handle(GetPaymentStatusesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

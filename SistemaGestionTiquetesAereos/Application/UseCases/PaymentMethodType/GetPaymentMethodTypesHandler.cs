using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPaymentMethodTypesHandler : IRequestHandler<GetPaymentMethodTypesQuery, IReadOnlyList<PaymentMethodType>>
{
    private readonly IPaymentMethodType _repository;

    public GetPaymentMethodTypesHandler(IPaymentMethodType repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<PaymentMethodType>> Handle(GetPaymentMethodTypesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

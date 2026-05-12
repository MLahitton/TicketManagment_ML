using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPaymentMethodsHandler : IRequestHandler<GetPaymentMethodsQuery, IReadOnlyList<PaymentMethod>>
{
    private readonly IPaymentMethod _repository;

    public GetPaymentMethodsHandler(IPaymentMethod repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<PaymentMethod>> Handle(GetPaymentMethodsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

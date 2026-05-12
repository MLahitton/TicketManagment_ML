using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPaymentMethodByIdHandler : IRequestHandler<GetPaymentMethodByIdQuery, PaymentMethod>
{
    private readonly IPaymentMethod _repository;

    public GetPaymentMethodByIdHandler(IPaymentMethod repository)
    {
        _repository = repository;
    }

    public async Task<PaymentMethod> Handle(GetPaymentMethodByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PaymentMethod", request.Id);
        }

        return entity;
    }
}

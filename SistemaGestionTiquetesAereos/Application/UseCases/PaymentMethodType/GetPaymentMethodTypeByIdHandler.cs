using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPaymentMethodTypeByIdHandler : IRequestHandler<GetPaymentMethodTypeByIdQuery, PaymentMethodType>
{
    private readonly IPaymentMethodType _repository;

    public GetPaymentMethodTypeByIdHandler(IPaymentMethodType repository)
    {
        _repository = repository;
    }

    public async Task<PaymentMethodType> Handle(GetPaymentMethodTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PaymentMethodType", request.Id);
        }

        return entity;
    }
}

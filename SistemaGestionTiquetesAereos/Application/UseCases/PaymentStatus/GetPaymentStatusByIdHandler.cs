using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPaymentStatusByIdHandler : IRequestHandler<GetPaymentStatusByIdQuery, PaymentStatus>
{
    private readonly IPaymentStatus _repository;

    public GetPaymentStatusByIdHandler(IPaymentStatus repository)
    {
        _repository = repository;
    }

    public async Task<PaymentStatus> Handle(GetPaymentStatusByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PaymentStatus", request.Id);
        }

        return entity;
    }
}

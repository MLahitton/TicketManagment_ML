using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPaymentByIdHandler : IRequestHandler<GetPaymentByIdQuery, Payment>
{
    private readonly IPayment _repository;

    public GetPaymentByIdHandler(IPayment repository)
    {
        _repository = repository;
    }

    public async Task<Payment> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Payment", request.Id);
        }

        return entity;
    }
}

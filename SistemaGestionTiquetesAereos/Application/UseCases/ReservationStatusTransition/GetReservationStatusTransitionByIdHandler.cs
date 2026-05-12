using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetReservationStatusTransitionByIdHandler : IRequestHandler<GetReservationStatusTransitionByIdQuery, ReservationStatusTransition>
{
    private readonly IReservationStatusTransition _repository;

    public GetReservationStatusTransitionByIdHandler(IReservationStatusTransition repository)
    {
        _repository = repository;
    }

    public async Task<ReservationStatusTransition> Handle(GetReservationStatusTransitionByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("ReservationStatusTransition", request.Id);
        }

        return entity;
    }
}

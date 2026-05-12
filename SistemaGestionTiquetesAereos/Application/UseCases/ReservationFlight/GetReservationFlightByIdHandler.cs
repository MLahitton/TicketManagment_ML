using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetReservationFlightByIdHandler : IRequestHandler<GetReservationFlightByIdQuery, ReservationFlight>
{
    private readonly IReservationFlight _repository;

    public GetReservationFlightByIdHandler(IReservationFlight repository)
    {
        _repository = repository;
    }

    public async Task<ReservationFlight> Handle(GetReservationFlightByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("ReservationFlight", request.Id);
        }

        return entity;
    }
}

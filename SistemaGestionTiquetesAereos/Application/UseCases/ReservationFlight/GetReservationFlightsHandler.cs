using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetReservationFlightsHandler : IRequestHandler<GetReservationFlightsQuery, IReadOnlyList<ReservationFlight>>
{
    private readonly IReservationFlight _repository;

    public GetReservationFlightsHandler(IReservationFlight repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<ReservationFlight>> Handle(GetReservationFlightsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

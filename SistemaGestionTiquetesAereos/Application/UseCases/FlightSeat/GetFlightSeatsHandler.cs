using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightSeatsHandler : IRequestHandler<GetFlightSeatsQuery, IReadOnlyList<FlightSeat>>
{
    private readonly IFlightSeat _repository;

    public GetFlightSeatsHandler(IFlightSeat repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<FlightSeat>> Handle(GetFlightSeatsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

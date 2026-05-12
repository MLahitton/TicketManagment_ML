using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightStatusTransitionsHandler : IRequestHandler<GetFlightStatusTransitionsQuery, IReadOnlyList<FlightStatusTransition>>
{
    private readonly IFlightStatusTransition _repository;

    public GetFlightStatusTransitionsHandler(IFlightStatusTransition repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<FlightStatusTransition>> Handle(GetFlightStatusTransitionsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

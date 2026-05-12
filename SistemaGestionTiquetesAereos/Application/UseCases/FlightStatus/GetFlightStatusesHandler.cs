using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightStatusesHandler : IRequestHandler<GetFlightStatusesQuery, IReadOnlyList<FlightStatus>>
{
    private readonly IFlightStatus _repository;

    public GetFlightStatusesHandler(IFlightStatus repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<FlightStatus>> Handle(GetFlightStatusesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

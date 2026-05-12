using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightRolesHandler : IRequestHandler<GetFlightRolesQuery, IReadOnlyList<FlightRole>>
{
    private readonly IFlightRole _repository;

    public GetFlightRolesHandler(IFlightRole repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<FlightRole>> Handle(GetFlightRolesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

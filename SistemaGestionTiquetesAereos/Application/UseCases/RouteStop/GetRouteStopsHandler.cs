using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRouteStopsHandler : IRequestHandler<GetRouteStopsQuery, IReadOnlyList<RouteStop>>
{
    private readonly IRouteStop _repository;

    public GetRouteStopsHandler(IRouteStop repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<RouteStop>> Handle(GetRouteStopsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

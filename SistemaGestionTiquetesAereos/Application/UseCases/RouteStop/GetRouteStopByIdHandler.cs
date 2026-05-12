using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRouteStopByIdHandler : IRequestHandler<GetRouteStopByIdQuery, RouteStop>
{
    private readonly IRouteStop _repository;

    public GetRouteStopByIdHandler(IRouteStop repository)
    {
        _repository = repository;
    }

    public async Task<RouteStop> Handle(GetRouteStopByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("RouteStop", request.Id);
        }

        return entity;
    }
}

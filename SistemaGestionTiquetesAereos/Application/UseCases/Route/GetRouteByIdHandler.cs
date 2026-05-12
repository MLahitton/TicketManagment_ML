using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRouteByIdHandler : IRequestHandler<GetRouteByIdQuery, Route>
{
    private readonly IRoute _repository;

    public GetRouteByIdHandler(IRoute repository)
    {
        _repository = repository;
    }

    public async Task<Route> Handle(GetRouteByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Route", request.Id);
        }

        return entity;
    }
}

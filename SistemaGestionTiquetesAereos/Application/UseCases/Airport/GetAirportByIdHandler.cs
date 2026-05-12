using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAirportByIdHandler : IRequestHandler<GetAirportByIdQuery, Airport>
{
    private readonly IAirport _repository;

    public GetAirportByIdHandler(IAirport repository)
    {
        _repository = repository;
    }

    public async Task<Airport> Handle(GetAirportByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Airport", request.Id);
        }

        return entity;
    }
}

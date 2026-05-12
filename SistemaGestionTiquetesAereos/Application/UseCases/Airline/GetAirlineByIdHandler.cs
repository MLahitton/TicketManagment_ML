using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAirlineByIdHandler : IRequestHandler<GetAirlineByIdQuery, Airline>
{
    private readonly IAirline _repository;

    public GetAirlineByIdHandler(IAirline repository)
    {
        _repository = repository;
    }

    public async Task<Airline> Handle(GetAirlineByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Airline", request.Id);
        }

        return entity;
    }
}

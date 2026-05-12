using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAirportAirlineByIdHandler : IRequestHandler<GetAirportAirlineByIdQuery, AirportAirline>
{
    private readonly IAirportAirline _repository;

    public GetAirportAirlineByIdHandler(IAirportAirline repository)
    {
        _repository = repository;
    }

    public async Task<AirportAirline> Handle(GetAirportAirlineByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("AirportAirline", request.Id);
        }

        return entity;
    }
}

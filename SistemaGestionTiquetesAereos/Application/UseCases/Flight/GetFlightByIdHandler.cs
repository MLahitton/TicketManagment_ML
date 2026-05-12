using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightByIdHandler : IRequestHandler<GetFlightByIdQuery, Flight>
{
    private readonly IFlight _repository;

    public GetFlightByIdHandler(IFlight repository)
    {
        _repository = repository;
    }

    public async Task<Flight> Handle(GetFlightByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Flight", request.Id);
        }

        return entity;
    }
}

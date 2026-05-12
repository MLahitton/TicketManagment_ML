using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightSeatByIdHandler : IRequestHandler<GetFlightSeatByIdQuery, FlightSeat>
{
    private readonly IFlightSeat _repository;

    public GetFlightSeatByIdHandler(IFlightSeat repository)
    {
        _repository = repository;
    }

    public async Task<FlightSeat> Handle(GetFlightSeatByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("FlightSeat", request.Id);
        }

        return entity;
    }
}

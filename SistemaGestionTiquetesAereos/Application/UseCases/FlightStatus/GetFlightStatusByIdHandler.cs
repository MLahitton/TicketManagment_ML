using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightStatusByIdHandler : IRequestHandler<GetFlightStatusByIdQuery, FlightStatus>
{
    private readonly IFlightStatus _repository;

    public GetFlightStatusByIdHandler(IFlightStatus repository)
    {
        _repository = repository;
    }

    public async Task<FlightStatus> Handle(GetFlightStatusByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("FlightStatus", request.Id);
        }

        return entity;
    }
}

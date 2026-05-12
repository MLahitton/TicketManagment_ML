using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightStatusTransitionByIdHandler : IRequestHandler<GetFlightStatusTransitionByIdQuery, FlightStatusTransition>
{
    private readonly IFlightStatusTransition _repository;

    public GetFlightStatusTransitionByIdHandler(IFlightStatusTransition repository)
    {
        _repository = repository;
    }

    public async Task<FlightStatusTransition> Handle(GetFlightStatusTransitionByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("FlightStatusTransition", request.Id);
        }

        return entity;
    }
}

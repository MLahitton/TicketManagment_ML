using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightAssignmentByIdHandler : IRequestHandler<GetFlightAssignmentByIdQuery, FlightAssignment>
{
    private readonly IFlightAssignment _repository;

    public GetFlightAssignmentByIdHandler(IFlightAssignment repository)
    {
        _repository = repository;
    }

    public async Task<FlightAssignment> Handle(GetFlightAssignmentByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("FlightAssignment", request.Id);
        }

        return entity;
    }
}

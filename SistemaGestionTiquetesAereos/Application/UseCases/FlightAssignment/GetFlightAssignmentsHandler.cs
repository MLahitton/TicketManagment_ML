using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightAssignmentsHandler : IRequestHandler<GetFlightAssignmentsQuery, IReadOnlyList<FlightAssignment>>
{
    private readonly IFlightAssignment _repository;

    public GetFlightAssignmentsHandler(IFlightAssignment repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<FlightAssignment>> Handle(GetFlightAssignmentsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

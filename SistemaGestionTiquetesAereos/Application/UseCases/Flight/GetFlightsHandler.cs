using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightsHandler : IRequestHandler<GetFlightsQuery, IReadOnlyList<Flight>>
{
    private readonly IFlight _repository;

    public GetFlightsHandler(IFlight repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Flight>> Handle(GetFlightsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

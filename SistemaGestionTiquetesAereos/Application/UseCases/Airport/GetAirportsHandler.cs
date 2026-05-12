using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAirportsHandler : IRequestHandler<GetAirportsQuery, IReadOnlyList<Airport>>
{
    private readonly IAirport _repository;

    public GetAirportsHandler(IAirport repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Airport>> Handle(GetAirportsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

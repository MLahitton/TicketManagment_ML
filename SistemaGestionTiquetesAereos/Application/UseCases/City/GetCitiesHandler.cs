using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCitiesHandler : IRequestHandler<GetCitiesQuery, IReadOnlyList<City>>
{
    private readonly ICity _repository;

    public GetCitiesHandler(ICity repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<City>> Handle(GetCitiesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

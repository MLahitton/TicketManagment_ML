using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCountriesHandler : IRequestHandler<GetCountriesQuery, IReadOnlyList<Country>>
{
    private readonly ICountry _repository;

    public GetCountriesHandler(ICountry repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Country>> Handle(GetCountriesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

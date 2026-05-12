using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCountryByIdHandler : IRequestHandler<GetCountryByIdQuery, Country>
{
    private readonly ICountry _repository;

    public GetCountryByIdHandler(ICountry repository)
    {
        _repository = repository;
    }

    public async Task<Country> Handle(GetCountryByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Country", request.Id);
        }

        return entity;
    }
}

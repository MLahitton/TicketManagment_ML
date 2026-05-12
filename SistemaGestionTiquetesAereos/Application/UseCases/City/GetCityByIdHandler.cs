using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCityByIdHandler : IRequestHandler<GetCityByIdQuery, City>
{
    private readonly ICity _repository;

    public GetCityByIdHandler(ICity repository)
    {
        _repository = repository;
    }

    public async Task<City> Handle(GetCityByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("City", request.Id);
        }

        return entity;
    }
}

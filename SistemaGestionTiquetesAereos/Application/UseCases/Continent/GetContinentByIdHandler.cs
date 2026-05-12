using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetContinentByIdHandler : IRequestHandler<GetContinentByIdQuery, Continent>
{
    private readonly IContinent _repository;

    public GetContinentByIdHandler(IContinent repository)
    {
        _repository = repository;
    }

    public async Task<Continent> Handle(GetContinentByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Continent", request.Id);
        }

        return entity;
    }
}

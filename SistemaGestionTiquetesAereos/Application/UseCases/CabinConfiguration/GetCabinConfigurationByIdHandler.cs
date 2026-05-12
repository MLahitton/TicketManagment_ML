using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCabinConfigurationByIdHandler : IRequestHandler<GetCabinConfigurationByIdQuery, CabinConfiguration>
{
    private readonly ICabinConfiguration _repository;

    public GetCabinConfigurationByIdHandler(ICabinConfiguration repository)
    {
        _repository = repository;
    }

    public async Task<CabinConfiguration> Handle(GetCabinConfigurationByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("CabinConfiguration", request.Id);
        }

        return entity;
    }
}

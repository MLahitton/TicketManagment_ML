using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRegionByIdHandler : IRequestHandler<GetRegionByIdQuery, Region>
{
    private readonly IRegion _repository;

    public GetRegionByIdHandler(IRegion repository)
    {
        _repository = repository;
    }

    public async Task<Region> Handle(GetRegionByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Region", request.Id);
        }

        return entity;
    }
}

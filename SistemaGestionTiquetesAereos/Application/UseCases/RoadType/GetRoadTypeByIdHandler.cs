using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRoadTypeByIdHandler : IRequestHandler<GetRoadTypeByIdQuery, RoadType>
{
    private readonly IRoadType _repository;

    public GetRoadTypeByIdHandler(IRoadType repository)
    {
        _repository = repository;
    }

    public async Task<RoadType> Handle(GetRoadTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("RoadType", request.Id);
        }

        return entity;
    }
}

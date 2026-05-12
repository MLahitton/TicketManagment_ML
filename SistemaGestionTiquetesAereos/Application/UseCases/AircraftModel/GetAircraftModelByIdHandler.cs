using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAircraftModelByIdHandler : IRequestHandler<GetAircraftModelByIdQuery, AircraftModel>
{
    private readonly IAircraftModel _repository;

    public GetAircraftModelByIdHandler(IAircraftModel repository)
    {
        _repository = repository;
    }

    public async Task<AircraftModel> Handle(GetAircraftModelByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("AircraftModel", request.Id);
        }

        return entity;
    }
}

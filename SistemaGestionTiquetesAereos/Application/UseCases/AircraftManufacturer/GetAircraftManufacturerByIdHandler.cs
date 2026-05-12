using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAircraftManufacturerByIdHandler : IRequestHandler<GetAircraftManufacturerByIdQuery, AircraftManufacturer>
{
    private readonly IAircraftManufacturer _repository;

    public GetAircraftManufacturerByIdHandler(IAircraftManufacturer repository)
    {
        _repository = repository;
    }

    public async Task<AircraftManufacturer> Handle(GetAircraftManufacturerByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("AircraftManufacturer", request.Id);
        }

        return entity;
    }
}

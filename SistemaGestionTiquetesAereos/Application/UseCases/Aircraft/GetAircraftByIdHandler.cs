using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAircraftByIdHandler : IRequestHandler<GetAircraftByIdQuery, Aircraft>
{
    private readonly IAircraft _repository;

    public GetAircraftByIdHandler(IAircraft repository)
    {
        _repository = repository;
    }

    public async Task<Aircraft> Handle(GetAircraftByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Aircraft", request.Id);
        }

        return entity;
    }
}

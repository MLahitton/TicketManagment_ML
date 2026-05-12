using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetSeatLocationTypeByIdHandler : IRequestHandler<GetSeatLocationTypeByIdQuery, SeatLocationType>
{
    private readonly ISeatLocationType _repository;

    public GetSeatLocationTypeByIdHandler(ISeatLocationType repository)
    {
        _repository = repository;
    }

    public async Task<SeatLocationType> Handle(GetSeatLocationTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("SeatLocationType", request.Id);
        }

        return entity;
    }
}

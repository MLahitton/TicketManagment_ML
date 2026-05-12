using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetReservationByIdHandler : IRequestHandler<GetReservationByIdQuery, Reservation>
{
    private readonly IReservation _repository;

    public GetReservationByIdHandler(IReservation repository)
    {
        _repository = repository;
    }

    public async Task<Reservation> Handle(GetReservationByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Reservation", request.Id);
        }

        return entity;
    }
}

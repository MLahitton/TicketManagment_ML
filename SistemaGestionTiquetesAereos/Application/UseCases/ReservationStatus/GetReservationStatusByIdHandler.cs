using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetReservationStatusByIdHandler : IRequestHandler<GetReservationStatusByIdQuery, ReservationStatus>
{
    private readonly IReservationStatus _repository;

    public GetReservationStatusByIdHandler(IReservationStatus repository)
    {
        _repository = repository;
    }

    public async Task<ReservationStatus> Handle(GetReservationStatusByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("ReservationStatus", request.Id);
        }

        return entity;
    }
}

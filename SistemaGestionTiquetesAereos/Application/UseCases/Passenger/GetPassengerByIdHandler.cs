using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPassengerByIdHandler : IRequestHandler<GetPassengerByIdQuery, Passenger>
{
    private readonly IPassenger _repository;

    public GetPassengerByIdHandler(IPassenger repository)
    {
        _repository = repository;
    }

    public async Task<Passenger> Handle(GetPassengerByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Passenger", request.Id);
        }

        return entity;
    }
}

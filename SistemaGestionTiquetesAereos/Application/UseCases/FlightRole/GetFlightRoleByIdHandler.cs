using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFlightRoleByIdHandler : IRequestHandler<GetFlightRoleByIdQuery, FlightRole>
{
    private readonly IFlightRole _repository;

    public GetFlightRoleByIdHandler(IFlightRole repository)
    {
        _repository = repository;
    }

    public async Task<FlightRole> Handle(GetFlightRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("FlightRole", request.Id);
        }

        return entity;
    }
}

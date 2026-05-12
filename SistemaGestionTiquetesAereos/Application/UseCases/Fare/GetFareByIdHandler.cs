using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFareByIdHandler : IRequestHandler<GetFareByIdQuery, Fare>
{
    private readonly IFare _repository;

    public GetFareByIdHandler(IFare repository)
    {
        _repository = repository;
    }

    public async Task<Fare> Handle(GetFareByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Fare", request.Id);
        }

        return entity;
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCabinTypeByIdHandler : IRequestHandler<GetCabinTypeByIdQuery, CabinType>
{
    private readonly ICabinType _repository;

    public GetCabinTypeByIdHandler(ICabinType repository)
    {
        _repository = repository;
    }

    public async Task<CabinType> Handle(GetCabinTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("CabinType", request.Id);
        }

        return entity;
    }
}

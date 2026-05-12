using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAddressByIdHandler : IRequestHandler<GetAddressByIdQuery, Address>
{
    private readonly IAddress _repository;

    public GetAddressByIdHandler(IAddress repository)
    {
        _repository = repository;
    }

    public async Task<Address> Handle(GetAddressByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Address", request.Id);
        }

        return entity;
    }
}

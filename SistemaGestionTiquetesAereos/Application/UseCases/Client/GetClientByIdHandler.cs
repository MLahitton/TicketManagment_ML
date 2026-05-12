using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetClientByIdHandler : IRequestHandler<GetClientByIdQuery, Client>
{
    private readonly IClient _repository;

    public GetClientByIdHandler(IClient repository)
    {
        _repository = repository;
    }

    public async Task<Client> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Client", request.Id);
        }

        return entity;
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRoleByIdHandler : IRequestHandler<GetRoleByIdQuery, Role>
{
    private readonly IRole _repository;

    public GetRoleByIdHandler(IRole repository)
    {
        _repository = repository;
    }

    public async Task<Role> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Role", request.Id);
        }

        return entity;
    }
}

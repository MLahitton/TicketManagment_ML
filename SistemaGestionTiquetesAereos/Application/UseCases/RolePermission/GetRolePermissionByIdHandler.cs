using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRolePermissionByIdHandler : IRequestHandler<GetRolePermissionByIdQuery, RolePermission>
{
    private readonly IRolePermission _repository;

    public GetRolePermissionByIdHandler(IRolePermission repository)
    {
        _repository = repository;
    }

    public async Task<RolePermission> Handle(GetRolePermissionByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("RolePermission", request.Id);
        }

        return entity;
    }
}

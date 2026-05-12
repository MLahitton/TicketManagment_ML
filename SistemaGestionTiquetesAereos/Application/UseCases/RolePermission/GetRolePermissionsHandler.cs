using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRolePermissionsHandler : IRequestHandler<GetRolePermissionsQuery, IReadOnlyList<RolePermission>>
{
    private readonly IRolePermission _repository;

    public GetRolePermissionsHandler(IRolePermission repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<RolePermission>> Handle(GetRolePermissionsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

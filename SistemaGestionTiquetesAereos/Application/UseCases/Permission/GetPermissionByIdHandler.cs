using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPermissionByIdHandler : IRequestHandler<GetPermissionByIdQuery, Permission>
{
    private readonly IPermission _repository;

    public GetPermissionByIdHandler(IPermission repository)
    {
        _repository = repository;
    }

    public async Task<Permission> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Permission", request.Id);
        }

        return entity;
    }
}

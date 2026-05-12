using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateRolePermissionHandler : IRequestHandler<CreateRolePermissionCommand, Guid>
{
    private readonly IRolePermission _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateRolePermissionHandler(IRolePermission repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateRolePermissionCommand request, CancellationToken cancellationToken)
    {


        var entity = new RolePermission(request.RoleId, request.PermissionId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

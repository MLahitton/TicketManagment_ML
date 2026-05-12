using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePermissionHandler : IRequestHandler<CreatePermissionCommand, Guid>
{
    private readonly IPermission _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePermissionHandler(IPermission repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw new DuplicateEntityException("Permission with the same Name already exists.");
        }

        var entity = new Permission(request.Name);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

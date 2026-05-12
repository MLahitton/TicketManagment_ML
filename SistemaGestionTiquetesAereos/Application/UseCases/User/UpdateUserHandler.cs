using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateUserHandler : IRequestHandler<UpdateUserCommand, bool>
{
    private readonly IUser _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserHandler(IUser repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("User", request.Id);
        }

        if (await _repository.ExistsByUserNameAsync(request.UserName, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("User with the same UserName already exists.");
        }

        entity.Update(request.PersonId, request.UserName, request.PasswordHash, request.RoleId);

        if (request.IsActive)
        {
            entity.Activate();
        }
        else
        {
            entity.Deactivate();
        }

        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

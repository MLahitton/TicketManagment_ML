using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateUserHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IUser _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserHandler(IUser repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByUserNameAsync(request.UserName, null, cancellationToken))
        {
            throw new DuplicateEntityException("User with the same UserName already exists.");
        }

        var entity = new User(request.PersonId, request.UserName, request.PasswordHash, request.RoleId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

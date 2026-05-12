using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateSessionHandler : IRequestHandler<CreateSessionCommand, Guid>
{
    private readonly ISession _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSessionHandler(ISession repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateSessionCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByTokenAsync(request.Token, null, cancellationToken))
        {
            throw new DuplicateEntityException("Session with the same Token already exists.");
        }

        var entity = new Session(request.UserId, request.Token, request.ExpiresAt, request.Status);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

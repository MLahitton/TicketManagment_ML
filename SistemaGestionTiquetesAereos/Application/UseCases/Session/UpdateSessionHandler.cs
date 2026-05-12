using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateSessionHandler : IRequestHandler<UpdateSessionCommand, bool>
{
    private readonly ISession _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSessionHandler(ISession repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateSessionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Session", request.Id);
        }

        if (await _repository.ExistsByTokenAsync(request.Token, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("Session with the same Token already exists.");
        }

        entity.Update(request.UserId, request.Token, request.ExpiresAt, request.Status);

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

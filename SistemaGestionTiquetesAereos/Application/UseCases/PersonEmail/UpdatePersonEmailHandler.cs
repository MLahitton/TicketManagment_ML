using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePersonEmailHandler : IRequestHandler<UpdatePersonEmailCommand, bool>
{
    private readonly IPersonEmail _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePersonEmailHandler(IPersonEmail repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdatePersonEmailCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PersonEmail", request.Id);
        }

        if (await _repository.ExistsByEmailAsync(request.Email, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("PersonEmail with the same Email already exists.");
        }

        entity.Update(request.Email, request.PersonId, request.EmailDomainId);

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

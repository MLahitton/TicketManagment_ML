using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePersonPhoneHandler : IRequestHandler<UpdatePersonPhoneCommand, bool>
{
    private readonly IPersonPhone _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePersonPhoneHandler(IPersonPhone repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdatePersonPhoneCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PersonPhone", request.Id);
        }

        if (await _repository.ExistsByNumberAsync(request.Number, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("PersonPhone with the same Number already exists.");
        }

        entity.Update(request.Number, request.PersonId, request.PhoneCodeId);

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

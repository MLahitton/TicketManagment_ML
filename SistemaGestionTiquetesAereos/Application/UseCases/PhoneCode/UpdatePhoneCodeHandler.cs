using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePhoneCodeHandler : IRequestHandler<UpdatePhoneCodeCommand, bool>
{
    private readonly IPhoneCode _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePhoneCodeHandler(IPhoneCode repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdatePhoneCodeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PhoneCode", request.Id);
        }

        if (await _repository.ExistsByCodeAsync(request.Code, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("PhoneCode with the same Code already exists.");
        }

        entity.Update(request.Code);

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

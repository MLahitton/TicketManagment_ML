using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePersonHandler : IRequestHandler<UpdatePersonCommand, bool>
{
    private readonly IPerson _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePersonHandler(IPerson repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdatePersonCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Person", request.Id);
        }

        if (await _repository.ExistsByDocumentNumberAsync(request.DocumentNumber, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("Person with the same DocumentNumber already exists.");
        }

        entity.Update(request.FirstName, request.LastName, request.DocumentNumber, request.DocumentTypeId);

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

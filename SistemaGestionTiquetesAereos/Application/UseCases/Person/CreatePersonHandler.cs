using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePersonHandler : IRequestHandler<CreatePersonCommand, Guid>
{
    private readonly IPerson _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePersonHandler(IPerson repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByDocumentNumberAsync(request.DocumentNumber, null, cancellationToken))
        {
            throw new DuplicateEntityException("Person with the same DocumentNumber already exists.");
        }

        var entity = new Person(request.FirstName, request.LastName, request.DocumentNumber, request.DocumentTypeId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

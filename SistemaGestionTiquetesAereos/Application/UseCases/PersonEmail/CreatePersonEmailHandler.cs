using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePersonEmailHandler : IRequestHandler<CreatePersonEmailCommand, Guid>
{
    private readonly IPersonEmail _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePersonEmailHandler(IPersonEmail repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePersonEmailCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByEmailAsync(request.Email, null, cancellationToken))
        {
            throw new DuplicateEntityException("PersonEmail with the same Email already exists.");
        }

        var entity = new PersonEmail(request.Email, request.PersonId, request.EmailDomainId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

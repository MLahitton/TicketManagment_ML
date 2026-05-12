using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePersonPhoneHandler : IRequestHandler<CreatePersonPhoneCommand, Guid>
{
    private readonly IPersonPhone _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePersonPhoneHandler(IPersonPhone repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePersonPhoneCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNumberAsync(request.Number, null, cancellationToken))
        {
            throw new DuplicateEntityException("PersonPhone with the same Number already exists.");
        }

        var entity = new PersonPhone(request.Number, request.PersonId, request.PhoneCodeId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePhoneCodeHandler : IRequestHandler<CreatePhoneCodeCommand, Guid>
{
    private readonly IPhoneCode _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePhoneCodeHandler(IPhoneCode repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePhoneCodeCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new DuplicateEntityException("PhoneCode with the same Code already exists.");
        }

        var entity = new PhoneCode(request.Code);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCardTypeHandler : IRequestHandler<CreateCardTypeCommand, Guid>
{
    private readonly ICardType _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCardTypeHandler(ICardType repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateCardTypeCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw new DuplicateEntityException("CardType with the same Name already exists.");
        }

        var entity = new CardType(request.Name);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

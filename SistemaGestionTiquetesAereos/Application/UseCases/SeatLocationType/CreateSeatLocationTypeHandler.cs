using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateSeatLocationTypeHandler : IRequestHandler<CreateSeatLocationTypeCommand, Guid>
{
    private readonly ISeatLocationType _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSeatLocationTypeHandler(ISeatLocationType repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateSeatLocationTypeCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw new DuplicateEntityException("SeatLocationType with the same Name already exists.");
        }

        var entity = new SeatLocationType(request.Name);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCityHandler : IRequestHandler<CreateCityCommand, Guid>
{
    private readonly ICity _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCityHandler(ICity repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateCityCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw new DuplicateEntityException("City with the same Name already exists.");
        }

        var entity = new City(request.Name, request.RegionId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

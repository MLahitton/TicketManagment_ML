using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateRegionHandler : IRequestHandler<CreateRegionCommand, Guid>
{
    private readonly IRegion _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateRegionHandler(IRegion repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateRegionCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw new DuplicateEntityException("Region with the same Name already exists.");
        }

        var entity = new Region(request.Name, request.CountryId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

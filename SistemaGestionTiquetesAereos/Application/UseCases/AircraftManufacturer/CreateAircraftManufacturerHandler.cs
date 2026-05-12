using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAircraftManufacturerHandler : IRequestHandler<CreateAircraftManufacturerCommand, Guid>
{
    private readonly IAircraftManufacturer _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAircraftManufacturerHandler(IAircraftManufacturer repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateAircraftManufacturerCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw new DuplicateEntityException("AircraftManufacturer with the same Name already exists.");
        }

        var entity = new AircraftManufacturer(request.Name);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAirportHandler : IRequestHandler<CreateAirportCommand, Guid>
{
    private readonly IAirport _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAirportHandler(IAirport repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateAirportCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByIataCodeAsync(request.IataCode, null, cancellationToken))
        {
            throw new DuplicateEntityException("Airport with the same IataCode already exists.");
        }

        if (await _repository.ExistsByIcaoCodeAsync(request.IcaoCode, null, cancellationToken))
        {
            throw new DuplicateEntityException("Airport with the same IcaoCode already exists.");
        }

        var entity = new Airport(request.Name, request.IataCode, request.IcaoCode, request.CityId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

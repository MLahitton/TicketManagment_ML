using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCabinConfigurationHandler : IRequestHandler<CreateCabinConfigurationCommand, Guid>
{
    private readonly ICabinConfiguration _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCabinConfigurationHandler(ICabinConfiguration repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateCabinConfigurationCommand request, CancellationToken cancellationToken)
    {


        var entity = new CabinConfiguration(request.AircraftId, request.CabinTypeId, request.SeatCount);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

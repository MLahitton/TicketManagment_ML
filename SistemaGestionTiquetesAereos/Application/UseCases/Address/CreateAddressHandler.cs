using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAddressHandler : IRequestHandler<CreateAddressCommand, Guid>
{
    private readonly IAddress _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAddressHandler(IAddress repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
    {


        var entity = new Address(request.Line1, request.PostalCode, request.CityId, request.RoadTypeId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePassengerHandler : IRequestHandler<CreatePassengerCommand, Guid>
{
    private readonly IPassenger _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePassengerHandler(IPassenger repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePassengerCommand request, CancellationToken cancellationToken)
    {


        var entity = new Passenger(request.PersonId, request.PassengerTypeId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

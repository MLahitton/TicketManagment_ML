using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateFlightStatusTransitionHandler : IRequestHandler<CreateFlightStatusTransitionCommand, Guid>
{
    private readonly IFlightStatusTransition _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFlightStatusTransitionHandler(IFlightStatusTransition repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateFlightStatusTransitionCommand request, CancellationToken cancellationToken)
    {


        var entity = new FlightStatusTransition(request.FlightId, request.FromStatusId, request.ToStatusId, request.ChangedAt);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateFlightStatusTransitionHandler : IRequestHandler<UpdateFlightStatusTransitionCommand, bool>
{
    private readonly IFlightStatusTransition _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFlightStatusTransitionHandler(IFlightStatusTransition repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateFlightStatusTransitionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("FlightStatusTransition", request.Id);
        }



        entity.Update(request.FlightId, request.FromStatusId, request.ToStatusId, request.ChangedAt);

        if (request.IsActive)
        {
            entity.Activate();
        }
        else
        {
            entity.Deactivate();
        }

        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

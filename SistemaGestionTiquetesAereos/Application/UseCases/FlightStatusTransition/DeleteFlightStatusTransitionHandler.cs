using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class DeleteFlightStatusTransitionHandler : IRequestHandler<DeleteFlightStatusTransitionCommand, bool>
{
    private readonly IFlightStatusTransition _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteFlightStatusTransitionHandler(IFlightStatusTransition repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteFlightStatusTransitionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("FlightStatusTransition", request.Id);
        }

        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class DeleteReservationStatusTransitionHandler : IRequestHandler<DeleteReservationStatusTransitionCommand, bool>
{
    private readonly IReservationStatusTransition _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteReservationStatusTransitionHandler(IReservationStatusTransition repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteReservationStatusTransitionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("ReservationStatusTransition", request.Id);
        }

        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

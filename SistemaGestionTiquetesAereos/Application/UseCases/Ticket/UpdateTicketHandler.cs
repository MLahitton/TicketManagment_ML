using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateTicketHandler : IRequestHandler<UpdateTicketCommand, bool>
{
    private readonly ITicket _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTicketHandler(ITicket repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Ticket", request.Id);
        }

        if (await _repository.ExistsByCodeAsync(request.Code, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("Ticket with the same Code already exists.");
        }

        entity.Update(request.Code, request.ReservationId, request.PassengerId, request.FlightId, request.TicketStatusId, request.IssuedAt);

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

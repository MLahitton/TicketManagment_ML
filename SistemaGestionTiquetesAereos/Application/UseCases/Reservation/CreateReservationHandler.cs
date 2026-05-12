using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateReservationHandler : IRequestHandler<CreateReservationCommand, Guid>
{
    private readonly IReservation _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateReservationHandler(IReservation repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new DuplicateEntityException("Reservation with the same Code already exists.");
        }

        var entity = new Reservation(request.Code, request.ClientId, request.ReservationStatusId, request.ReservedAt);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

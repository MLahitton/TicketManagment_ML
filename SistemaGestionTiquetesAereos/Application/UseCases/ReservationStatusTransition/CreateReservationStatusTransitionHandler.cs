using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateReservationStatusTransitionHandler : IRequestHandler<CreateReservationStatusTransitionCommand, Guid>
{
    private readonly IReservationStatusTransition _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateReservationStatusTransitionHandler(IReservationStatusTransition repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateReservationStatusTransitionCommand request, CancellationToken cancellationToken)
    {


        var entity = new ReservationStatusTransition(request.ReservationId, request.FromStatusId, request.ToStatusId, request.ChangedAt);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

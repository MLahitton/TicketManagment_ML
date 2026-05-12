using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateTicketHandler : IRequestHandler<CreateTicketCommand, Guid>
{
    private readonly ITicket _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTicketHandler(ITicket repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new DuplicateEntityException("Ticket with the same Code already exists.");
        }

        var entity = new Ticket(request.Code, request.ReservationId, request.PassengerId, request.FlightId, request.TicketStatusId, request.IssuedAt);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

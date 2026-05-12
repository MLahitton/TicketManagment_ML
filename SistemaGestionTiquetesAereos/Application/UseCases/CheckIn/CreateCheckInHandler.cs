using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCheckInHandler : IRequestHandler<CreateCheckInCommand, Guid>
{
    private readonly ICheckIn _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCheckInHandler(ICheckIn repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateCheckInCommand request, CancellationToken cancellationToken)
    {


        var entity = new CheckIn(request.TicketId, request.CheckInStatusId, request.CheckedInAt);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

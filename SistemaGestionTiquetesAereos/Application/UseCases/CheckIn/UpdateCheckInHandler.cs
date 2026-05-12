using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateCheckInHandler : IRequestHandler<UpdateCheckInCommand, bool>
{
    private readonly ICheckIn _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCheckInHandler(ICheckIn repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateCheckInCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("CheckIn", request.Id);
        }



        entity.Update(request.TicketId, request.CheckInStatusId, request.CheckedInAt);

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

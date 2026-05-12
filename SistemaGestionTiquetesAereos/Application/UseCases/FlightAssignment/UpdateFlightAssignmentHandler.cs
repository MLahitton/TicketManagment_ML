using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateFlightAssignmentHandler : IRequestHandler<UpdateFlightAssignmentCommand, bool>
{
    private readonly IFlightAssignment _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFlightAssignmentHandler(IFlightAssignment repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateFlightAssignmentCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("FlightAssignment", request.Id);
        }



        entity.Update(request.FlightId, request.StaffId, request.FlightRoleId);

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

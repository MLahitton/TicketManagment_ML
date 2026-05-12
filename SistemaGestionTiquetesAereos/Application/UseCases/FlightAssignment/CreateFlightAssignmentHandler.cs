using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateFlightAssignmentHandler : IRequestHandler<CreateFlightAssignmentCommand, Guid>
{
    private readonly IFlightAssignment _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFlightAssignmentHandler(IFlightAssignment repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateFlightAssignmentCommand request, CancellationToken cancellationToken)
    {


        var entity = new FlightAssignment(request.FlightId, request.StaffId, request.FlightRoleId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

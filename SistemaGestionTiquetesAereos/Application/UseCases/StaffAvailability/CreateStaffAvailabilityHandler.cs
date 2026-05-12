using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateStaffAvailabilityHandler : IRequestHandler<CreateStaffAvailabilityCommand, Guid>
{
    private readonly IStaffAvailability _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateStaffAvailabilityHandler(IStaffAvailability repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateStaffAvailabilityCommand request, CancellationToken cancellationToken)
    {


        var entity = new StaffAvailability(request.StaffId, request.AvailabilityStatusId, request.AvailableFrom, request.AvailableTo);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

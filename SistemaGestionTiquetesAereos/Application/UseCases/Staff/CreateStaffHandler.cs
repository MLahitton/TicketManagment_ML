using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateStaffHandler : IRequestHandler<CreateStaffCommand, Guid>
{
    private readonly IStaff _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateStaffHandler(IStaff repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
    {


        var entity = new Staff(request.PersonId, request.StaffPositionId, request.AirlineId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

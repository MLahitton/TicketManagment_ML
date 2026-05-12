using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class DeletePassengerTypeHandler : IRequestHandler<DeletePassengerTypeCommand, bool>
{
    private readonly IPassengerType _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeletePassengerTypeHandler(IPassengerType repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeletePassengerTypeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PassengerType", request.Id);
        }

        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

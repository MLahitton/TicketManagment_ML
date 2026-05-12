using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAirlineHandler : IRequestHandler<CreateAirlineCommand, Guid>
{
    private readonly IAirline _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAirlineHandler(IAirline repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateAirlineCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw new DuplicateEntityException("Airline with the same Name already exists.");
        }

        if (await _repository.ExistsByIataCodeAsync(request.IataCode, null, cancellationToken))
        {
            throw new DuplicateEntityException("Airline with the same IataCode already exists.");
        }

        var entity = new Airline(request.Name, request.IataCode);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

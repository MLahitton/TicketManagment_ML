using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAirportAirlineHandler : IRequestHandler<CreateAirportAirlineCommand, Guid>
{
    private readonly IAirportAirline _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAirportAirlineHandler(IAirportAirline repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateAirportAirlineCommand request, CancellationToken cancellationToken)
    {


        var entity = new AirportAirline(request.AirportId, request.AirlineId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

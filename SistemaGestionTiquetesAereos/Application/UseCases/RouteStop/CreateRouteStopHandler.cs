using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateRouteStopHandler : IRequestHandler<CreateRouteStopCommand, Guid>
{
    private readonly IRouteStop _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateRouteStopHandler(IRouteStop repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateRouteStopCommand request, CancellationToken cancellationToken)
    {


        var entity = new RouteStop(request.RouteId, request.AirportId, request.StopOrder);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateRouteHandler : IRequestHandler<CreateRouteCommand, Guid>
{
    private readonly IRoute _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateRouteHandler(IRoute repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateRouteCommand request, CancellationToken cancellationToken)
    {


        var entity = new Route(request.Name, request.OriginAirportId, request.DestinationAirportId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

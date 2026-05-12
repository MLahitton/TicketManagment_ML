using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPhoneCodeByIdHandler : IRequestHandler<GetPhoneCodeByIdQuery, PhoneCode>
{
    private readonly IPhoneCode _repository;

    public GetPhoneCodeByIdHandler(IPhoneCode repository)
    {
        _repository = repository;
    }

    public async Task<PhoneCode> Handle(GetPhoneCodeByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PhoneCode", request.Id);
        }

        return entity;
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPhoneCodesHandler : IRequestHandler<GetPhoneCodesQuery, IReadOnlyList<PhoneCode>>
{
    private readonly IPhoneCode _repository;

    public GetPhoneCodesHandler(IPhoneCode repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<PhoneCode>> Handle(GetPhoneCodesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

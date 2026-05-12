using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetEmailDomainsHandler : IRequestHandler<GetEmailDomainsQuery, IReadOnlyList<EmailDomain>>
{
    private readonly IEmailDomain _repository;

    public GetEmailDomainsHandler(IEmailDomain repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<EmailDomain>> Handle(GetEmailDomainsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

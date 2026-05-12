using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetEmailDomainByIdHandler : IRequestHandler<GetEmailDomainByIdQuery, EmailDomain>
{
    private readonly IEmailDomain _repository;

    public GetEmailDomainByIdHandler(IEmailDomain repository)
    {
        _repository = repository;
    }

    public async Task<EmailDomain> Handle(GetEmailDomainByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("EmailDomain", request.Id);
        }

        return entity;
    }
}

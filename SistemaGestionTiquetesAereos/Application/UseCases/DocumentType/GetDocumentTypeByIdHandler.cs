using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetDocumentTypeByIdHandler : IRequestHandler<GetDocumentTypeByIdQuery, DocumentType>
{
    private readonly IDocumentType _repository;

    public GetDocumentTypeByIdHandler(IDocumentType repository)
    {
        _repository = repository;
    }

    public async Task<DocumentType> Handle(GetDocumentTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("DocumentType", request.Id);
        }

        return entity;
    }
}

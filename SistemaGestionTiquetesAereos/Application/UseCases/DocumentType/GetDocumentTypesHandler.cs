using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetDocumentTypesHandler : IRequestHandler<GetDocumentTypesQuery, IReadOnlyList<DocumentType>>
{
    private readonly IDocumentType _repository;

    public GetDocumentTypesHandler(IDocumentType repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<DocumentType>> Handle(GetDocumentTypesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}

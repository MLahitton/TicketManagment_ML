using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IDocumentType
{
    Task<IReadOnlyList<DocumentType>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DocumentType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(DocumentType entity, CancellationToken cancellationToken = default);
    void Update(DocumentType entity);
    void Delete(DocumentType entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

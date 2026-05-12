using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IPerson
{
    Task<IReadOnlyList<Person>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Person?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Person entity, CancellationToken cancellationToken = default);
    void Update(Person entity);
    void Delete(Person entity);
    Task<bool> ExistsByDocumentNumberAsync(string documentNumber, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

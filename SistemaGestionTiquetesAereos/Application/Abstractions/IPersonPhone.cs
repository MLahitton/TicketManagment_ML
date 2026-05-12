using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IPersonPhone
{
    Task<IReadOnlyList<PersonPhone>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PersonPhone?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(PersonPhone entity, CancellationToken cancellationToken = default);
    void Update(PersonPhone entity);
    void Delete(PersonPhone entity);
    Task<bool> ExistsByNumberAsync(string number, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

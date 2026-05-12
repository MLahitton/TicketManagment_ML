using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface ISession
{
    Task<IReadOnlyList<Session>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Session?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Session entity, CancellationToken cancellationToken = default);
    void Update(Session entity);
    void Delete(Session entity);
    Task<bool> ExistsByTokenAsync(string token, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface ITicketStatus
{
    Task<IReadOnlyList<TicketStatus>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TicketStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(TicketStatus entity, CancellationToken cancellationToken = default);
    void Update(TicketStatus entity);
    void Delete(TicketStatus entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

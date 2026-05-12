using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IPassengerType
{
    Task<IReadOnlyList<PassengerType>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PassengerType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(PassengerType entity, CancellationToken cancellationToken = default);
    void Update(PassengerType entity);
    void Delete(PassengerType entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

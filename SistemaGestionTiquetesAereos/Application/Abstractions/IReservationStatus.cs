using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IReservationStatus
{
    Task<IReadOnlyList<ReservationStatus>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ReservationStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(ReservationStatus entity, CancellationToken cancellationToken = default);
    void Update(ReservationStatus entity);
    void Delete(ReservationStatus entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IReservationStatusTransition
{
    Task<IReadOnlyList<ReservationStatusTransition>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ReservationStatusTransition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(ReservationStatusTransition entity, CancellationToken cancellationToken = default);
    void Update(ReservationStatusTransition entity);
    void Delete(ReservationStatusTransition entity);
}

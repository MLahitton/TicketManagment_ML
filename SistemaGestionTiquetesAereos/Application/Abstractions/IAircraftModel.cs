using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IAircraftModel
{
    Task<IReadOnlyList<AircraftModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<AircraftModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(AircraftModel entity, CancellationToken cancellationToken = default);
    void Update(AircraftModel entity);
    void Delete(AircraftModel entity);
}

using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IAircraftManufacturer
{
    Task<IReadOnlyList<AircraftManufacturer>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<AircraftManufacturer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(AircraftManufacturer entity, CancellationToken cancellationToken = default);
    void Update(AircraftManufacturer entity);
    void Delete(AircraftManufacturer entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

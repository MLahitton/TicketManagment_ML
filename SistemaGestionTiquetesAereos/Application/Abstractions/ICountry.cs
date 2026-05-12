using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface ICountry
{
    Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Country?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Country entity, CancellationToken cancellationToken = default);
    void Update(Country entity);
    void Delete(Country entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

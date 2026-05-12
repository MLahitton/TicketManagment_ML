using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IPersonEmail
{
    Task<IReadOnlyList<PersonEmail>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PersonEmail?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(PersonEmail entity, CancellationToken cancellationToken = default);
    void Update(PersonEmail entity);
    void Delete(PersonEmail entity);
    Task<bool> ExistsByEmailAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

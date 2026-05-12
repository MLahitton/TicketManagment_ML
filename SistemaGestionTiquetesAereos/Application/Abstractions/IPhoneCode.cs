using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IPhoneCode
{
    Task<IReadOnlyList<PhoneCode>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PhoneCode?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(PhoneCode entity, CancellationToken cancellationToken = default);
    void Update(PhoneCode entity);
    void Delete(PhoneCode entity);
    Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

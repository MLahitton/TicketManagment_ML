using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IEmailDomain
{
    Task<IReadOnlyList<EmailDomain>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<EmailDomain?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(EmailDomain entity, CancellationToken cancellationToken = default);
    void Update(EmailDomain entity);
    void Delete(EmailDomain entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

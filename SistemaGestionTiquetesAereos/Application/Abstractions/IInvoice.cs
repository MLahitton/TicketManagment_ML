using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IInvoice
{
    Task<IReadOnlyList<Invoice>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Invoice entity, CancellationToken cancellationToken = default);
    void Update(Invoice entity);
    void Delete(Invoice entity);
    Task<bool> ExistsByInvoiceNumberAsync(string invoiceNumber, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

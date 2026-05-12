using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IInvoiceItem
{
    Task<IReadOnlyList<InvoiceItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<InvoiceItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(InvoiceItem entity, CancellationToken cancellationToken = default);
    void Update(InvoiceItem entity);
    void Delete(InvoiceItem entity);
}

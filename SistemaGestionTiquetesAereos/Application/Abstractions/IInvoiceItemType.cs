using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IInvoiceItemType
{
    Task<IReadOnlyList<InvoiceItemType>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<InvoiceItemType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(InvoiceItemType entity, CancellationToken cancellationToken = default);
    void Update(InvoiceItemType entity);
    void Delete(InvoiceItemType entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

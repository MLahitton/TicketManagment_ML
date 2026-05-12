using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IPaymentStatus
{
    Task<IReadOnlyList<PaymentStatus>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PaymentStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(PaymentStatus entity, CancellationToken cancellationToken = default);
    void Update(PaymentStatus entity);
    void Delete(PaymentStatus entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

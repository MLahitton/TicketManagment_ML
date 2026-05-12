using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IPaymentMethodType
{
    Task<IReadOnlyList<PaymentMethodType>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PaymentMethodType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(PaymentMethodType entity, CancellationToken cancellationToken = default);
    void Update(PaymentMethodType entity);
    void Delete(PaymentMethodType entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

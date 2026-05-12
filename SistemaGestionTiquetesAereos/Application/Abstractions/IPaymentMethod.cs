using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IPaymentMethod
{
    Task<IReadOnlyList<PaymentMethod>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PaymentMethod?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(PaymentMethod entity, CancellationToken cancellationToken = default);
    void Update(PaymentMethod entity);
    void Delete(PaymentMethod entity);
}

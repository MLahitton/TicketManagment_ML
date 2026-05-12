using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface ICardType
{
    Task<IReadOnlyList<CardType>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CardType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(CardType entity, CancellationToken cancellationToken = default);
    void Update(CardType entity);
    void Delete(CardType entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

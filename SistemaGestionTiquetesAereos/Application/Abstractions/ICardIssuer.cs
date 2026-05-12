using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface ICardIssuer
{
    Task<IReadOnlyList<CardIssuer>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CardIssuer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(CardIssuer entity, CancellationToken cancellationToken = default);
    void Update(CardIssuer entity);
    void Delete(CardIssuer entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

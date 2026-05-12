using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class CardTypeRepository : ICardType
{
    private readonly AppDbContext _context;

    public CardTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CardType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<CardType>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<CardType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<CardType>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(CardType entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<CardType>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(CardType entity)
    {
        _context.Set<CardType>().Update(entity);
    }

    public void Delete(CardType entity)
    {
        _context.Set<CardType>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<CardType>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

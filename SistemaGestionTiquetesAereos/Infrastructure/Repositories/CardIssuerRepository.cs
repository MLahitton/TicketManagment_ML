using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class CardIssuerRepository : ICardIssuer
{
    private readonly AppDbContext _context;

    public CardIssuerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CardIssuer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<CardIssuer>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<CardIssuer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<CardIssuer>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(CardIssuer entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<CardIssuer>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(CardIssuer entity)
    {
        _context.Set<CardIssuer>().Update(entity);
    }

    public void Delete(CardIssuer entity)
    {
        _context.Set<CardIssuer>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<CardIssuer>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

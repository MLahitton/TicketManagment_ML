using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class TicketStatusRepository : ITicketStatus
{
    private readonly AppDbContext _context;

    public TicketStatusRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TicketStatus>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<TicketStatus>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<TicketStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<TicketStatus>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(TicketStatus entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<TicketStatus>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(TicketStatus entity)
    {
        _context.Set<TicketStatus>().Update(entity);
    }

    public void Delete(TicketStatus entity)
    {
        _context.Set<TicketStatus>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<TicketStatus>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

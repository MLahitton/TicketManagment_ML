using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class TicketRepository : ITicket
{
    private readonly AppDbContext _context;

    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Ticket>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Ticket>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Ticket>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Ticket entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Ticket>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Ticket entity)
    {
        _context.Set<Ticket>().Update(entity);
    }

    public void Delete(Ticket entity)
    {
        _context.Set<Ticket>().Remove(entity);
    }

    public async Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (code ?? string.Empty).Trim();
        return await _context.Set<Ticket>()
            .AsNoTracking()
            .AnyAsync(x => x.Code == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

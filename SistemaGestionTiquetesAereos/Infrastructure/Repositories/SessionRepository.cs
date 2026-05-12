using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class SessionRepository : ISession
{
    private readonly AppDbContext _context;

    public SessionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Session>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Session>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Session?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Session>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Session entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Session>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Session entity)
    {
        _context.Set<Session>().Update(entity);
    }

    public void Delete(Session entity)
    {
        _context.Set<Session>().Remove(entity);
    }

    public async Task<bool> ExistsByTokenAsync(string token, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (token ?? string.Empty).Trim();
        return await _context.Set<Session>()
            .AsNoTracking()
            .AnyAsync(x => x.Token == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class RouteRepository : IRoute
{
    private readonly AppDbContext _context;

    public RouteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Route>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Route>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Route?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Route>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Route entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Route>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Route entity)
    {
        _context.Set<Route>().Update(entity);
    }

    public void Delete(Route entity)
    {
        _context.Set<Route>().Remove(entity);
    }
}

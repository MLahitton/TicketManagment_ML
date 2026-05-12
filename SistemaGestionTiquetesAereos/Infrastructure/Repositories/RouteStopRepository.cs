using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class RouteStopRepository : IRouteStop
{
    private readonly AppDbContext _context;

    public RouteStopRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<RouteStop>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<RouteStop>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<RouteStop?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<RouteStop>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(RouteStop entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<RouteStop>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(RouteStop entity)
    {
        _context.Set<RouteStop>().Update(entity);
    }

    public void Delete(RouteStop entity)
    {
        _context.Set<RouteStop>().Remove(entity);
    }
}

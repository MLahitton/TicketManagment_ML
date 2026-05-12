using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class AirportAirlineRepository : IAirportAirline
{
    private readonly AppDbContext _context;

    public AirportAirlineRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AirportAirline>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<AirportAirline>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<AirportAirline?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AirportAirline>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(AirportAirline entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<AirportAirline>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(AirportAirline entity)
    {
        _context.Set<AirportAirline>().Update(entity);
    }

    public void Delete(AirportAirline entity)
    {
        _context.Set<AirportAirline>().Remove(entity);
    }
}

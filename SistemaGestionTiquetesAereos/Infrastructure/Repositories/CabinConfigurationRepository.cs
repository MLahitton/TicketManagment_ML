using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class CabinConfigurationRepository : ICabinConfiguration
{
    private readonly AppDbContext _context;

    public CabinConfigurationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CabinConfiguration>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<CabinConfiguration>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<CabinConfiguration?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<CabinConfiguration>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(CabinConfiguration entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<CabinConfiguration>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(CabinConfiguration entity)
    {
        _context.Set<CabinConfiguration>().Update(entity);
    }

    public void Delete(CabinConfiguration entity)
    {
        _context.Set<CabinConfiguration>().Remove(entity);
    }
}

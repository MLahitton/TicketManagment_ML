using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class FareRepository : IFare
{
    private readonly AppDbContext _context;

    public FareRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Fare>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Fare>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Fare?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Fare>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Fare entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Fare>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Fare entity)
    {
        _context.Set<Fare>().Update(entity);
    }

    public void Delete(Fare entity)
    {
        _context.Set<Fare>().Remove(entity);
    }
}

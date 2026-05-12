using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class PassengerRepository : IPassenger
{
    private readonly AppDbContext _context;

    public PassengerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Passenger>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Passenger>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Passenger?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Passenger>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Passenger entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Passenger>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Passenger entity)
    {
        _context.Set<Passenger>().Update(entity);
    }

    public void Delete(Passenger entity)
    {
        _context.Set<Passenger>().Remove(entity);
    }
}

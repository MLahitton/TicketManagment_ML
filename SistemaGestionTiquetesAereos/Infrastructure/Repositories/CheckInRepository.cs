using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class CheckInRepository : ICheckIn
{
    private readonly AppDbContext _context;

    public CheckInRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CheckIn>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<CheckIn>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<CheckIn?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<CheckIn>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(CheckIn entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<CheckIn>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(CheckIn entity)
    {
        _context.Set<CheckIn>().Update(entity);
    }

    public void Delete(CheckIn entity)
    {
        _context.Set<CheckIn>().Remove(entity);
    }
}

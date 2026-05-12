using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class StaffAvailabilityRepository : IStaffAvailability
{
    private readonly AppDbContext _context;

    public StaffAvailabilityRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StaffAvailability>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<StaffAvailability>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<StaffAvailability?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<StaffAvailability>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(StaffAvailability entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<StaffAvailability>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(StaffAvailability entity)
    {
        _context.Set<StaffAvailability>().Update(entity);
    }

    public void Delete(StaffAvailability entity)
    {
        _context.Set<StaffAvailability>().Remove(entity);
    }
}

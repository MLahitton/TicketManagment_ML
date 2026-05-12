using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class StaffRepository : IStaff
{
    private readonly AppDbContext _context;

    public StaffRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Staff>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Staff>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Staff?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Staff>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Staff entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Staff>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Staff entity)
    {
        _context.Set<Staff>().Update(entity);
    }

    public void Delete(Staff entity)
    {
        _context.Set<Staff>().Remove(entity);
    }
}

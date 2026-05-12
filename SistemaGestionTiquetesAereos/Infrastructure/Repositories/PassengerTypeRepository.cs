using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class PassengerTypeRepository : IPassengerType
{
    private readonly AppDbContext _context;

    public PassengerTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PassengerType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<PassengerType>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PassengerType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PassengerType>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(PassengerType entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<PassengerType>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(PassengerType entity)
    {
        _context.Set<PassengerType>().Update(entity);
    }

    public void Delete(PassengerType entity)
    {
        _context.Set<PassengerType>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<PassengerType>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

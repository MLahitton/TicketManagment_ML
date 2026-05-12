using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class PersonEmailRepository : IPersonEmail
{
    private readonly AppDbContext _context;

    public PersonEmailRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PersonEmail>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<PersonEmail>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PersonEmail?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PersonEmail>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(PersonEmail entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<PersonEmail>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(PersonEmail entity)
    {
        _context.Set<PersonEmail>().Update(entity);
    }

    public void Delete(PersonEmail entity)
    {
        _context.Set<PersonEmail>().Remove(entity);
    }

    public async Task<bool> ExistsByEmailAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (email ?? string.Empty).Trim();
        return await _context.Set<PersonEmail>()
            .AsNoTracking()
            .AnyAsync(x => x.Email == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class UserRepository : IUser
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<User>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(User entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<User>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(User entity)
    {
        _context.Set<User>().Update(entity);
    }

    public void Delete(User entity)
    {
        _context.Set<User>().Remove(entity);
    }

    public async Task<bool> ExistsByUserNameAsync(string userName, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (userName ?? string.Empty).Trim();
        return await _context.Set<User>()
            .AsNoTracking()
            .AnyAsync(x => x.UserName == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

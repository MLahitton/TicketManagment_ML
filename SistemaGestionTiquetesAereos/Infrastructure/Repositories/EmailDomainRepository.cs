using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class EmailDomainRepository : IEmailDomain
{
    private readonly AppDbContext _context;

    public EmailDomainRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<EmailDomain>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<EmailDomain>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<EmailDomain?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<EmailDomain>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(EmailDomain entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<EmailDomain>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(EmailDomain entity)
    {
        _context.Set<EmailDomain>().Update(entity);
    }

    public void Delete(EmailDomain entity)
    {
        _context.Set<EmailDomain>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<EmailDomain>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class InvoiceRepository : IInvoice
{
    private readonly AppDbContext _context;

    public InvoiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Invoice>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Invoice>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Invoice>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Invoice entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Invoice>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Invoice entity)
    {
        _context.Set<Invoice>().Update(entity);
    }

    public void Delete(Invoice entity)
    {
        _context.Set<Invoice>().Remove(entity);
    }

    public async Task<bool> ExistsByInvoiceNumberAsync(string invoiceNumber, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (invoiceNumber ?? string.Empty).Trim();
        return await _context.Set<Invoice>()
            .AsNoTracking()
            .AnyAsync(x => x.InvoiceNumber == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

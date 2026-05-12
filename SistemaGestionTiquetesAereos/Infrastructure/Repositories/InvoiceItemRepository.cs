using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class InvoiceItemRepository : IInvoiceItem
{
    private readonly AppDbContext _context;

    public InvoiceItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<InvoiceItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<InvoiceItem>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<InvoiceItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<InvoiceItem>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(InvoiceItem entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<InvoiceItem>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(InvoiceItem entity)
    {
        _context.Set<InvoiceItem>().Update(entity);
    }

    public void Delete(InvoiceItem entity)
    {
        _context.Set<InvoiceItem>().Remove(entity);
    }
}

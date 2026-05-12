using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class DocumentTypeRepository : IDocumentType
{
    private readonly AppDbContext _context;

    public DocumentTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<DocumentType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<DocumentType>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<DocumentType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<DocumentType>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(DocumentType entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<DocumentType>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(DocumentType entity)
    {
        _context.Set<DocumentType>().Update(entity);
    }

    public void Delete(DocumentType entity)
    {
        _context.Set<DocumentType>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<DocumentType>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}

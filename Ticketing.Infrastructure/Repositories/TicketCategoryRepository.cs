using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Data;

namespace Ticketing.Infrastructure.Repositories;

public sealed class TicketCategoryRepository : ITicketCategoryRepository
{
    private readonly TicketingDbContext _context;

    public TicketCategoryRepository(TicketingDbContext context)
    {
        _context = context;
    }

    public async Task<List<TicketCategory>> GetByProductIdAsync(
        Guid productId,
        CancellationToken ct)
    {
        return await _context.TicketCategories
            .Where(x => x.ProductId == productId && x.IsActive)
            .ToListAsync(ct);
    }

    public async Task AddAsync(
    TicketCategory category,
    CancellationToken cancellationToken)
    {
        _context.TicketCategories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);
    }

}

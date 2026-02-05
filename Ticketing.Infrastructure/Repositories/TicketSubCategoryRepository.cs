using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Data;

namespace Ticketing.Infrastructure.Repositories;

public sealed class TicketSubCategoryRepository : ITicketSubCategoryRepository
{
    private readonly TicketingDbContext _context;

    public TicketSubCategoryRepository(TicketingDbContext context)
    {
        _context = context;
    }

    public async Task<List<TicketSubCategory>> GetByCategoryIdAsync(
        Guid categoryId,
        CancellationToken ct)
    {
        return await _context.TicketSubCategories
            .Where(x => x.CategoryId == categoryId && x.IsActive)
            .ToListAsync(ct);
    }

    public async Task AddAsync(
        TicketSubCategory subCategory,
        CancellationToken cancellationToken)
    {
        await _context.TicketSubCategories.AddAsync(subCategory, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

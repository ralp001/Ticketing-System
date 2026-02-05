using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Data;

namespace Ticketing.Infrastructure.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly TicketingDbContext _context;

    public ProductRepository(TicketingDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync(CancellationToken ct)
        => await _context.Products.ToListAsync(ct);

    public async Task AddAsync(Product product, CancellationToken ct)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync(ct);
    }

    public async Task ToggleStatusAsync(Guid productId, CancellationToken ct)
    {
        var product = await _context.Products.FindAsync(productId);
        product!.IsActive = !product.IsActive;
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Product>> GetActiveAsync(
    CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync(cancellationToken);
    }

}

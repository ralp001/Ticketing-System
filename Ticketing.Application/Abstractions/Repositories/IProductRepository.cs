using Ticketing.Domain.Entities;

namespace Ticketing.Application.Abstractions.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(CancellationToken ct);
    Task AddAsync(Product product, CancellationToken ct);
    Task ToggleStatusAsync(Guid productId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Product>> GetActiveAsync(
    CancellationToken cancellationToken);


}

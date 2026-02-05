using Ticketing.Domain.Entities;

namespace Ticketing.Application.Abstractions.Repositories;

public interface ITicketCategoryRepository
{
    Task<List<TicketCategory>> GetByProductIdAsync(Guid productId, CancellationToken ct);
    Task AddAsync(
    TicketCategory category,
    CancellationToken cancellationToken);

}

using Ticketing.Domain.Entities;

namespace Ticketing.Application.Abstractions.Repositories;

public interface ITicketSubCategoryRepository
{
    Task<List<TicketSubCategory>> GetByCategoryIdAsync(Guid categoryId, CancellationToken ct);
    Task AddAsync(
       TicketSubCategory subCategory,
       CancellationToken cancellationToken
   );
}

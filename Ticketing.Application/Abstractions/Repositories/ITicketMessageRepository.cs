using Ticketing.Domain.Entities;

namespace Ticketing.Application.Abstractions.Repositories;

public interface ITicketMessageRepository
{
    Task AddAsync(TicketMessage message, CancellationToken ct);
    Task<List<TicketMessage>> GetByTicketIdAsync(Guid ticketId, CancellationToken ct);
}

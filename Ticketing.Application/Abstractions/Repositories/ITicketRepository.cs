using Ticketing.Application.DTOs.Tickets;
using Ticketing.Domain.Entities;

public interface ITicketRepository
{
    Task AddAsync(Ticket ticket, CancellationToken ct);
    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken ct);

    // Suggestion: Return a DTO list for the 'My Tickets' page to save memory
    Task<IReadOnlyList<TicketDto>> GetByUserIdAsync(Guid userId, CancellationToken ct);

    Task<IReadOnlyList<TicketDto>> GetAllAsync(CancellationToken cancellationToken);

    Task UpdateStatusAsync(
        Guid ticketId,
        TicketStatus status,
        CancellationToken cancellationToken);
}
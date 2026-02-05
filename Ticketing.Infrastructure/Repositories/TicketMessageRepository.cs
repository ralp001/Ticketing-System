using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Data;

namespace Ticketing.Infrastructure.Repositories;

public sealed class TicketMessageRepository : ITicketMessageRepository
{
    private readonly TicketingDbContext _context;

    public TicketMessageRepository(TicketingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(TicketMessage message, CancellationToken ct)
    {
        _context.TicketMessages.Add(message);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<List<TicketMessage>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken ct)
    {
        return await _context.TicketMessages
            .Where(x => x.TicketId == ticketId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(ct);
    }
}

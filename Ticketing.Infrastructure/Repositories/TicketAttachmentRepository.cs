using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Data;

namespace Ticketing.Infrastructure.Repositories;

public sealed class TicketAttachmentRepository : ITicketAttachmentRepository
{
    private readonly TicketingDbContext _context;

    public TicketAttachmentRepository(TicketingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        TicketAttachment attachment,
        CancellationToken ct)
    {
        _context.TicketAttachments.Add(attachment);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<List<TicketAttachment>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken ct)
    {
        return await _context.TicketAttachments
            .Where(x => x.TicketId == ticketId)
            .ToListAsync(ct);
    }
}

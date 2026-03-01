using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.DTOs.Tickets;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Data;

namespace Ticketing.Infrastructure.Repositories;

public sealed class TicketRepository : ITicketRepository
{
    private readonly TicketingDbContext _context;

    public TicketRepository(TicketingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Ticket ticket, CancellationToken ct)
    {
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<Ticket?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _context.Tickets.FirstOrDefaultAsync(x => x.Id == id, ct);

    // UPDATED: Now returns TicketDto and matches the interface
    public async Task<IReadOnlyList<TicketDto>> GetByUserIdAsync(Guid userId, CancellationToken ct)
    {
        return await _context.Tickets
            .AsNoTracking()
            .Where(x => x.CreatedByUserId == userId)
            .Select(t => new TicketDto
            {
                Id = t.Id,
                ProductId = t.ProductId,
                CategoryId = t.CategoryId,
                SubCategoryId = t.SubCategoryId,
                TicketSubject = t.TicketSubject,
                TicketDescription = t.TicketDescription,
                Status = t.Status,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync(ct);
    }

    public async Task UpdateStatusAsync(
        Guid ticketId,
        TicketStatus status,
        CancellationToken ct)
    {
        var ticket = await _context.Tickets.FindAsync(new object[] { ticketId }, ct);
        if (ticket != null)
        {
            ticket.Status = status;
            await _context.SaveChangesAsync(ct);
        }
    }

    public async Task<IReadOnlyList<TicketDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Tickets
            .AsNoTracking()
            .Select(t => new TicketDto
            {
                Id = t.Id,
                ProductId = t.ProductId,
                CategoryId = t.CategoryId,
                SubCategoryId = t.SubCategoryId,
                TicketSubject = t.TicketSubject,
                TicketDescription = t.TicketDescription,
                Status = t.Status,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}
using Ticketing.Domain.Entities;

namespace Ticketing.Application.Abstractions.Repositories;

public interface ITicketAttachmentRepository
{
    Task AddAsync(TicketAttachment attachment, CancellationToken ct);
    Task<List<TicketAttachment>> GetByTicketIdAsync(Guid ticketId, CancellationToken ct);
}

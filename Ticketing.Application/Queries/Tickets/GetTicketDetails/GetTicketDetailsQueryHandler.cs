using MediatR;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.DTOs.Tickets;

namespace Ticketing.Application.Queries.Tickets.GetTicketDetails;

public sealed class GetTicketDetailsQueryHandler
    : IRequestHandler<GetTicketDetailsQuery, TicketDetailDto>
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ITicketMessageRepository _messageRepository;
    private readonly ITicketAttachmentRepository _attachmentRepository;

    public GetTicketDetailsQueryHandler(
        ITicketRepository ticketRepository,
        ITicketMessageRepository messageRepository,
        ITicketAttachmentRepository attachmentRepository)
    {
        _ticketRepository = ticketRepository;
        _messageRepository = messageRepository;
        _attachmentRepository = attachmentRepository;
    }

    public async Task<TicketDetailDto> Handle(
        GetTicketDetailsQuery request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository
            .GetByIdAsync(request.TicketId, cancellationToken);

        if (ticket is null)
            throw new InvalidOperationException("Ticket not found");

        var messages = await _messageRepository
            .GetByTicketIdAsync(ticket.Id, cancellationToken);

        var attachments = await _attachmentRepository
            .GetByTicketIdAsync(ticket.Id, cancellationToken);

        return new TicketDetailDto
        {
            Id = ticket.Id,
            Subject = ticket.Subject,
            Description = ticket.Description,
            Status = ticket.Status.ToString(),
            CreatedAt = ticket.CreatedAt,

            Messages = messages.Select(m => new TicketMessageDto
            {
                Message = m.Message,
                SenderUserId = m.SenderUserId,
                CreatedAt = m.CreatedAt
            }).ToList(),

            Attachments = attachments.Select(a => new TicketAttachmentDto
            {
                FileName = a.FileName,
                ContentType = a.ContentType,
                StoragePath = a.StoragePath,
                UploadedAt = a.UploadedAt
            }).ToList()
        };
    }
}

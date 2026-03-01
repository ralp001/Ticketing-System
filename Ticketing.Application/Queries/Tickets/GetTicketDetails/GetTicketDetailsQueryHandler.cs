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
            TicketSubject = ticket.TicketSubject,
            TicketDescription = ticket.TicketDescription,
            Status = ticket.Status.ToString(),
            CreatedAt = ticket.CreatedAt,

            TicketMessagesContent = messages.Select(m => new TicketMessageDto
            {
                TicketMessageContent = m.TicketMessageContent,
                SenderUserId = m.SenderUserId,
                CreatedAt = m.CreatedAt
            }).ToList(),

            Attachments = attachments.Select(a => new TicketAttachmentDto
            {
                AttachmentFileName = a.AttachmentFileName,
                AttachmentContentType = a.AttachmentContentType,
                AttachmentStoragePath = a.AttachmentStoragePath,
                UploadedAt = a.UploadedAt
            }).ToList()
        };
    }
}

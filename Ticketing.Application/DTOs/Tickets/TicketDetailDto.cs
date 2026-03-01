namespace Ticketing.Application.DTOs.Tickets;

public sealed class TicketDetailDto
{
    public Guid Id { get; init; }
    public string TicketSubject { get; init; } = default!;
    public string TicketDescription { get; init; } = default!;
    public string Status { get; init; } = default!;
    public DateTime CreatedAt { get; init; }

    public List<TicketMessageDto> TicketMessagesContent { get; init; } = [];
    public List<TicketAttachmentDto> Attachments { get; init; } = [];
}

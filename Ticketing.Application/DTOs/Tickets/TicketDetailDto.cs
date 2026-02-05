namespace Ticketing.Application.DTOs.Tickets;

public sealed class TicketDetailDto
{
    public Guid Id { get; init; }
    public string Subject { get; init; } = default!;
    public string Description { get; init; } = default!;
    public string Status { get; init; } = default!;
    public DateTime CreatedAt { get; init; }

    public List<TicketMessageDto> Messages { get; init; } = [];
    public List<TicketAttachmentDto> Attachments { get; init; } = [];
}

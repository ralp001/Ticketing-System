namespace Ticketing.Application.DTOs.Tickets;

public sealed class TicketMessageDto
{
    public string TicketMessageContent { get; init; } = default!;
    public Guid SenderUserId { get; init; }
    public DateTime CreatedAt { get; init; }
}

namespace Ticketing.Application.DTOs.Tickets;

public sealed class TicketMessageDto
{
    public string Message { get; init; } = default!;
    public Guid SenderUserId { get; init; }
    public DateTime CreatedAt { get; init; }
}

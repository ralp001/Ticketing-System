namespace Ticketing.Domain.Entities;

public sealed class TicketMessage
{
    public Guid Id { get; set; }

    public Guid TicketId { get; set; }

    public Guid SenderUserId { get; set; }

    public string TicketMessageContent { get; set; } = default!;

    public DateTime CreatedAt { get; set; }
}

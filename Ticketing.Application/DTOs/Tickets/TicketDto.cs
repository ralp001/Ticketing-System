namespace Ticketing.Application.DTOs.Tickets;

public sealed class TicketDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid SubCategoryId { get; set; }

    public string Subject { get; set; } = default!;
    public string Description { get; set; } = default!;

    public TicketStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

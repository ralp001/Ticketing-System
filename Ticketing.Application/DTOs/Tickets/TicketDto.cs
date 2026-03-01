namespace Ticketing.Application.DTOs.Tickets;

public sealed class TicketDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid SubCategoryId { get; set; }

    public string TicketSubject { get; set; } = default!;
    public string TicketDescription { get; set; } = default!;

    public TicketStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

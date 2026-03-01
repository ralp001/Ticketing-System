namespace Ticketing.Application.DTOs.Tickets;

public sealed class TicketSummaryDto
{
    public Guid Id { get; init; }
    public string TicketSubject { get; init; } = default!;
    public string Status { get; init; } = default!;
    public DateTime CreatedAt { get; init; }
}

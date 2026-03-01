using Ticketing.Domain.Entities;

public sealed class Ticket
{
    public Guid Id { get; set; }
    public Guid CreatedByUserId { get; set; }
    public User User { get; set; } = default!; // Added link to User

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!; // Added

    public Guid CategoryId { get; set; }
    public TicketCategory Category { get; set; } = default!; // Added

    public Guid SubCategoryId { get; set; }
    public TicketSubCategory SubCategory { get; set; } = default!; // Added

    public string TicketSubject { get; set; } = default!;
    public string TicketDescription { get; set; } = default!;
    public TicketStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
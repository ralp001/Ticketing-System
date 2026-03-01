namespace Ticketing.Domain.Entities;

public sealed class Product
{
    public Guid Id { get; set; }
    public string ProductName { get; set; } = default!;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    // Add this: Navigation property for Categories
    public ICollection<TicketCategory> Categories { get; set; } = new List<TicketCategory>();
}
using Ticketing.Domain.Entities;

public sealed class TicketCategory
{
    public Guid Id { get; set; }
    public string CategoryName { get; set; } = default!;
    public bool IsActive { get; set; }

    // Foreign Key
    public Guid ProductId { get; set; }

    // Navigation Properties
    public Product Product { get; set; } = default!;
    public ICollection<TicketSubCategory> SubCategories { get; set; } = new List<TicketSubCategory>();
}
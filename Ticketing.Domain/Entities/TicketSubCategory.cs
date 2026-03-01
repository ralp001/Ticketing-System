public class TicketSubCategory
{
    public Guid Id { get; set; }
    public string SubCategoryName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    // The link to Category
    public Guid CategoryId { get; set; }
    public TicketCategory Category { get; set; } = null!;
}
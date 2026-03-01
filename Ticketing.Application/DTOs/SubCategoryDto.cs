namespace Ticketing.Application.DTOs;

public sealed class SubCategoryDto
{
    public Guid Id { get; set; }
    public string SubCategoryName { get; set; } = default!;
}

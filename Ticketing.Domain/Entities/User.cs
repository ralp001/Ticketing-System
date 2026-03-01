public sealed class User
{
    public Guid Id { get; set; }
    public string UserEmail { get; set; } = default!;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    // Added: To see all tickets owned by this user
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
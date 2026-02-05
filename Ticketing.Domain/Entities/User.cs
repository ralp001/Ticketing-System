public sealed class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    // Added: To see all tickets owned by this user
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
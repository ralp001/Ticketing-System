using MediatR;

namespace Ticketing.Events;

// 1. Initial Creation
public record TicketCreatedEvent : INotification
{
    public Guid TicketId { get; init; }
    public Guid UserId { get; init; }
    public string Subject { get; init; } = default!;
    public string Category { get; init; } = default!;
    public string Priority { get; init; } = default!;
    public string Status { get; init; } = "Open";
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}

// 2. Status Updates (Crucial for Logs API)
public record TicketStatusChangedEvent : INotification
{
    public Guid TicketId { get; init; }
    public string OldStatus { get; init; } = default!;
    public string NewStatus { get; init; } = default!;
    public Guid ChangedByUserId { get; init; }
    public DateTime UpdatedAt { get; init; } = DateTime.UtcNow;
}

// 3. Communication Tracking
public record TicketMessageAddedEvent : INotification
{
    public Guid MessageId { get; init; }
    public Guid TicketId { get; init; }
    public Guid SenderId { get; init; }
    public string MessagePreview { get; init; } = default!;
    public DateTime SentAt { get; init; } = DateTime.UtcNow;
}

// 4. Responsibility Tracking
public record TicketAssignedEvent : INotification
{
    public Guid TicketId { get; init; }
    public Guid AssignedToUserId { get; init; }
    public DateTime AssignedAt { get; init; } = DateTime.UtcNow;
}

public record UserPermissionUpdatedEvent
{
    public Guid UserId { get; init; }
    public string NewRole { get; init; } = default!;
    public string Reason { get; init; } = default!;
    public DateTime ChangedAt { get; init; } = DateTime.UtcNow;
}
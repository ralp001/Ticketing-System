using MediatR;

namespace Ticketing.Events;

// --- SCHEMA DISCOVERY (The Enrollment Event) ---
public class SchemaDiscoveryEvent : INotification
{
    public string api_name { get; set; } = "ticketing-api"; // Unique for this service
    public List<TableSchema> tables { get; set; } = new();
    public string hash { get; set; } = string.Empty;
    public string timestamp { get; set; } = DateTime.UtcNow.ToString("o");
}

public class TableSchema
{
    public string table_name { get; set; } = default!;
    public List<DataTypeInfo> data_types { get; set; } = new();
}


public class DataTypeInfo
{
    public string field_name { get; set; } = string.Empty;
    public string field_type { get; set; } = string.Empty;
}

// --- BUSINESS EVENTS (Updated for Naming Consistency) ---

// 1. Ticket Creation
public record TicketCreatedEvent : INotification
{
    public Guid TicketId { get; init; }
    public Guid UserId { get; init; }
    public string TicketSubject { get; init; } = default!; // Updated Name
    public string CategoryName { get; init; } = default!;   // Updated Name
    public string Status { get; init; } = "Open";
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}

// 2. Status Updates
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
    public string TicketMessageContent { get; init; } = default!; // Updated Name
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
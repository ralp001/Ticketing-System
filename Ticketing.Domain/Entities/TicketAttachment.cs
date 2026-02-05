namespace Ticketing.Domain.Entities;

public sealed class TicketAttachment
{
    public Guid Id { get; set; }

    public Guid TicketId { get; set; }

    public string FileName { get; set; } = default!;
    public string ContentType { get; set; } = default!;
    public string StoragePath { get; set; } = default!;

    public DateTime UploadedAt { get; set; }
}

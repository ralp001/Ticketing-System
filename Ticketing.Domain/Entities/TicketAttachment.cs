namespace Ticketing.Domain.Entities;

public sealed class TicketAttachment
{
    public Guid Id { get; set; }

    public Guid TicketId { get; set; }

    public string AttachmentFileName { get; set; } = default!;
    public string AttachmentContentType { get; set; } = default!;
    public string AttachmentStoragePath { get; set; } = default!;

    public DateTime UploadedAt { get; set; }
}

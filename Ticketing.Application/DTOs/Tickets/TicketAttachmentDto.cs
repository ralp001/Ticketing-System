namespace Ticketing.Application.DTOs.Tickets;

public sealed class TicketAttachmentDto
{
    public string AttachmentFileName { get; init; } = default!;
    public string AttachmentContentType { get; init; } = default!;
    public string AttachmentStoragePath { get; init; } = default!;
    public DateTime UploadedAt { get; init; }
}

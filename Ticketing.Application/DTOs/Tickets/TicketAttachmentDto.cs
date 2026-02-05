namespace Ticketing.Application.DTOs.Tickets;

public sealed class TicketAttachmentDto
{
    public string FileName { get; init; } = default!;
    public string ContentType { get; init; } = default!;
    public string StoragePath { get; init; } = default!;
    public DateTime UploadedAt { get; init; }
}

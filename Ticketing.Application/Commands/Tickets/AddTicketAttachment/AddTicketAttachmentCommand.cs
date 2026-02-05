using MediatR;

namespace Ticketing.Application.Commands.Tickets.AddTicketAttachment;

public sealed record AddTicketAttachmentCommand(
    Guid TicketId,
    string FileName,
    string ContentType,
    string StoragePath
) : IRequest;

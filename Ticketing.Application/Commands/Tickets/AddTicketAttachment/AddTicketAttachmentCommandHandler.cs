using MediatR;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Domain.Entities;

namespace Ticketing.Application.Commands.Tickets.AddTicketAttachment;

public sealed class AddTicketAttachmentCommandHandler
    : IRequestHandler<AddTicketAttachmentCommand>
{
    private readonly ITicketAttachmentRepository _attachmentRepository;

    public AddTicketAttachmentCommandHandler(
        ITicketAttachmentRepository attachmentRepository)
    {
        _attachmentRepository = attachmentRepository;
    }

    public async Task Handle(
        AddTicketAttachmentCommand request,
        CancellationToken cancellationToken)
    {
        var attachment = new TicketAttachment
        {
            Id = Guid.NewGuid(),
            TicketId = request.TicketId,
            FileName = request.FileName,
            ContentType = request.ContentType,
            StoragePath = request.StoragePath,
            UploadedAt = DateTime.UtcNow
        };

        await _attachmentRepository.AddAsync(attachment, cancellationToken);
    }
}

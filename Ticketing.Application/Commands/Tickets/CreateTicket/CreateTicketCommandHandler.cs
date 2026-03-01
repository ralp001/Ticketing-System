using MediatR;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Domain.Entities;
using Ticketing.Events; // Ensure this reference is added

namespace Ticketing.Application.Commands.Tickets.CreateTicket;

public sealed class CreateTicketCommandHandler
    : IRequestHandler<CreateTicketCommand, Guid>
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IPublisher _publisher; // Injected for MediatR Notifications

    public CreateTicketCommandHandler(
        ITicketRepository ticketRepository,
        IPublisher publisher)
    {
        _ticketRepository = ticketRepository;
        _publisher = publisher;
    }

    public async Task<Guid> Handle(
        CreateTicketCommand request,
        CancellationToken cancellationToken)
    {
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            CreatedByUserId = request.CreatedByUserId,
            ProductId = request.ProductId,
            CategoryId = request.CategoryId,
            SubCategoryId = request.SubCategoryId,
            TicketSubject = request.Subject,
            TicketDescription = request.Description,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        // 1. Save to the Database (PostgreSQL)
        await _ticketRepository.AddAsync(ticket, cancellationToken);

        // 2. Publish the Event (Triggers the Kafka Notification Handler)
        await _publisher.Publish(new TicketCreatedEvent
        {
            TicketId = ticket.Id,
            UserId = ticket.CreatedByUserId,
            TicketSubject = ticket.TicketSubject,
            CategoryName = ticket.CategoryId.ToString(), // Or however you resolve the name
            //Priority = "Medium", // Set based on your logic
            Status = ticket.Status.ToString(),
            CreatedAt = ticket.CreatedAt
        }, cancellationToken);

        return ticket.Id;
    }
}
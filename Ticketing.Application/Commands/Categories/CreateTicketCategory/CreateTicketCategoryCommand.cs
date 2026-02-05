using MediatR;

namespace Ticketing.Application.Commands.Categories.CreateTicketCategory;

public sealed record CreateTicketCategoryCommand(
    Guid ProductId,
    string Name
) : IRequest<Guid>;

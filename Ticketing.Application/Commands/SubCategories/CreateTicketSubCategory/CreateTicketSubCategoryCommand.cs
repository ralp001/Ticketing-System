using MediatR;

namespace Ticketing.Application.Commands.SubCategories.CreateTicketSubCategory;

public sealed record CreateTicketSubCategoryCommand(
    Guid CategoryId,
    string Name
) : IRequest<Guid>;

using MediatR;
using Ticketing.Application.DTOs;

namespace Ticketing.Application.Queries.Categories.GetCategoriesByProduct;

public sealed record GetCategoriesByProductQuery(
    Guid ProductId
) : IRequest<IReadOnlyList<CategoryDto>>;

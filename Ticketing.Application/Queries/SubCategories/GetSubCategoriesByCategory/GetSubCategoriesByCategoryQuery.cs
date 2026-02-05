using MediatR;
using Ticketing.Application.DTOs;

namespace Ticketing.Application.Queries.SubCategories.GetSubCategoriesByCategory;

public sealed record GetSubCategoriesByCategoryQuery(
    Guid CategoryId
) : IRequest<IReadOnlyList<SubCategoryDto>>;

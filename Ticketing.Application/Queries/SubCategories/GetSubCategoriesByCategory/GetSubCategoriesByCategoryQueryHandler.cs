using MediatR;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.DTOs;

namespace Ticketing.Application.Queries.SubCategories.GetSubCategoriesByCategory;

public sealed class GetSubCategoriesByCategoryQueryHandler
    : IRequestHandler<GetSubCategoriesByCategoryQuery, IReadOnlyList<SubCategoryDto>>
{
    private readonly ITicketSubCategoryRepository _repository;

    public GetSubCategoriesByCategoryQueryHandler(
        ITicketSubCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<SubCategoryDto>> Handle(
        GetSubCategoriesByCategoryQuery request,
        CancellationToken cancellationToken)
    {
        var subCategories = await _repository
            .GetByCategoryIdAsync(request.CategoryId, cancellationToken);
        return subCategories
    .Select(sc => new SubCategoryDto
    {
        Id = sc.Id,
        SubCategoryName = sc.SubCategoryName
    })
    .ToList();

    }
}

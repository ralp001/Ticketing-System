using MediatR;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.DTOs;

namespace Ticketing.Application.Queries.Categories.GetCategoriesByProduct;

public sealed class GetCategoriesByProductQueryHandler
    : IRequestHandler<GetCategoriesByProductQuery, IReadOnlyList<CategoryDto>>
{
    private readonly ITicketCategoryRepository _repository;

    public GetCategoriesByProductQueryHandler(
        ITicketCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<CategoryDto>> Handle(
        GetCategoriesByProductQuery request,
        CancellationToken cancellationToken)
    {
        var categories = await _repository
            .GetByProductIdAsync(request.ProductId, cancellationToken);
        return categories
    .Select(c => new CategoryDto(
        c.Id,
        c.CategoryName
    ))
    .ToList();

    }
}

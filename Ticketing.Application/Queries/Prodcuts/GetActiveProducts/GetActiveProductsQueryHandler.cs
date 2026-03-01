using MediatR;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.DTOs;

namespace Ticketing.Application.Queries.Products.GetActiveProducts;

public sealed class GetActiveProductsQueryHandler
    : IRequestHandler<GetActiveProductsQuery, IReadOnlyList<ProductDto>>
{
    private readonly IProductRepository _repository;

    public GetActiveProductsQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ProductDto>> Handle(
        GetActiveProductsQuery request,
        CancellationToken cancellationToken)
    {
        var products = await _repository.GetActiveAsync(cancellationToken);

        return products
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.ProductName
            })
            .ToList();

    }
}


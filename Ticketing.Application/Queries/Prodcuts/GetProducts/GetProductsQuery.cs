using MediatR;
using Ticketing.Application.DTOs;

namespace Ticketing.Application.Queries.Products.GetProducts;

public sealed record GetProductsQuery
    : IRequest<IReadOnlyList<ProductDto>>;

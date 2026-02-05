using MediatR;
using Ticketing.Application.DTOs;

namespace Ticketing.Application.Queries.Products.GetActiveProducts;

public sealed record GetActiveProductsQuery
    : IRequest<IReadOnlyList<ProductDto>>;

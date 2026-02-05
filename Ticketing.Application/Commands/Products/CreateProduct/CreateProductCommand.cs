using MediatR;

namespace Ticketing.Application.Commands.Products.CreateProduct;

public sealed record CreateProductCommand(
    string Name
) : IRequest<Guid>;

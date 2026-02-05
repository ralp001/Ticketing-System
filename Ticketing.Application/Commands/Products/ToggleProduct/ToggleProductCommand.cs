using MediatR;

namespace Ticketing.Application.Commands.Products.ToggleProduct;

public sealed record ToggleProductCommand(Guid ProductId) : IRequest;

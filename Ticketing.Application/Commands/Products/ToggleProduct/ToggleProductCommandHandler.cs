using MediatR;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Abstractions.Repositories;

namespace Ticketing.Application.Commands.Products.ToggleProduct;

public sealed class ToggleProductCommandHandler
    : IRequestHandler<ToggleProductCommand>
{
    private readonly IProductRepository _repository;

    public ToggleProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        ToggleProductCommand request,
        CancellationToken cancellationToken)
    {
        await _repository.ToggleStatusAsync(
            request.ProductId,
            cancellationToken);
    }
}

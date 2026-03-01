using MediatR;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Domain.Entities;

namespace Ticketing.Application.Commands.Categories.CreateTicketCategory;

public sealed class CreateTicketCategoryCommandHandler
    : IRequestHandler<CreateTicketCategoryCommand, Guid>
{
    private readonly ITicketCategoryRepository _repository;

    public CreateTicketCategoryCommandHandler(
        ITicketCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateTicketCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = new TicketCategory
        {
            Id = Guid.NewGuid(),
            ProductId = request.ProductId,
            CategoryName = request.Name,
            IsActive = true
        };

        await _repository.AddAsync(category, cancellationToken);
        return category.Id;
    }
}

using MediatR;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Domain.Entities;

namespace Ticketing.Application.Commands.SubCategories.CreateTicketSubCategory;

public sealed class CreateTicketSubCategoryCommandHandler
    : IRequestHandler<CreateTicketSubCategoryCommand, Guid>
{
    private readonly ITicketSubCategoryRepository _repository;

    public CreateTicketSubCategoryCommandHandler(
        ITicketSubCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateTicketSubCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var sub = new TicketSubCategory
        {
            Id = Guid.NewGuid(),
            CategoryId = request.CategoryId,
            SubCategoryName = request.Name,
            IsActive = true
        };

        await _repository.AddAsync(sub, cancellationToken);
        return sub.Id;
    }
}

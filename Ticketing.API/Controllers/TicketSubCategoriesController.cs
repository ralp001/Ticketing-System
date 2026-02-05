using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Commands.SubCategories.CreateTicketSubCategory;
using Ticketing.Application.Queries.SubCategories.GetSubCategoriesByCategory;

namespace Ticketing.API.Controllers;

[Authorize(Roles = "Support")]
[ApiController]
[Route("api/v1/support/subcategories")]
public sealed class TicketSubCategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketSubCategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTicketSubCategoryCommand command)
    {
        var id = await _mediator.Send(command);
        return Ok(id);
    }

    [HttpGet("by-category/{categoryId}")]
    public async Task<IActionResult> ByCategory(Guid categoryId)
    {
        return Ok(await _mediator.Send(
            new GetSubCategoriesByCategoryQuery(categoryId)));
    }
}

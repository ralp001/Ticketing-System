using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Commands.Categories.CreateTicketCategory;
using Ticketing.Application.Queries.Categories.GetCategoriesByProduct;

namespace Ticketing.API.Controllers;

[Authorize(Roles = "Support")]
[ApiController]
[Route("api/v1/support/categories")]
public sealed class TicketCategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketCategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTicketCategoryCommand command)
    {
        var id = await _mediator.Send(command);
        return Ok(id);
    }

    [HttpGet("by-product/{productId}")]
    public async Task<IActionResult> ByProduct(Guid productId)
    {
        return Ok(await _mediator.Send(
            new GetCategoriesByProductQuery(productId)));
    }
}

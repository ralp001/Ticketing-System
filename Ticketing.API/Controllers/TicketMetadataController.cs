using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Queries.Categories.GetCategoriesByProduct;
using Ticketing.Application.Queries.Products.GetActiveProducts;
using Ticketing.Application.Queries.SubCategories.GetSubCategoriesByCategory;

[Authorize]
[ApiController]
[Route("api/v1")]
public sealed class TicketMetadataController(IMediator _mediator) : ControllerBase
{
    [HttpGet("products/active")]
    public async Task<IActionResult> Products()
        => Ok(await _mediator.Send(new GetActiveProductsQuery()));

    // Changed from "categories/{productId}" to "categories"
    [HttpGet("categories")]
    public async Task<IActionResult> Categories([FromQuery] Guid productId)
        => Ok(await _mediator.Send(new GetCategoriesByProductQuery(productId)));

    // Changed from "subcategories/{categoryId}" to "subcategories"
    [HttpGet("subcategories")]
    public async Task<IActionResult> SubCategories([FromQuery] Guid categoryId)
        => Ok(await _mediator.Send(new GetSubCategoriesByCategoryQuery(categoryId)));
}
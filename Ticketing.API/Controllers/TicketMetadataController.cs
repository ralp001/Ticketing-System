using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Queries.Categories.GetCategoriesByProduct;
using Ticketing.Application.Queries.Products.GetActiveProducts;
using Ticketing.Application.Queries.SubCategories.GetSubCategoriesByCategory;

//[Authorize]
[AllowAnonymous]
[ApiController]
[Route("ticketing/api/v1/metadata")]
[Tags("2. Customer Support Portal (Customer Role)")]
public sealed class TicketMetadataController(IMediator mediator) : ControllerBase
{
    [HttpGet("active-products")]
    public async Task<IActionResult> Products()
        => Ok(await mediator.Send(new GetActiveProductsQuery()));

    [HttpGet("categories-by-product")]
    public async Task<IActionResult> Categories([FromQuery] Guid productId)
        => Ok(await mediator.Send(new GetCategoriesByProductQuery(productId)));

    [HttpGet("subcategories-by-category")]
    public async Task<IActionResult> SubCategories([FromQuery] Guid categoryId)
        => Ok(await mediator.Send(new GetSubCategoriesByCategoryQuery(categoryId)));
}
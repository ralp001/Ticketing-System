using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Commands.Categories.CreateTicketCategory;
using Ticketing.Application.Commands.Products.CreateProduct;
using Ticketing.Application.Commands.Products.ToggleProduct;
using Ticketing.Application.Commands.SubCategories.CreateTicketSubCategory;
using Ticketing.Application.Queries.Products.GetProducts;

//[Authorize(Roles = "Support")]
[AllowAnonymous] // Remove this in production, added for testing purposes
[ApiController]
[Route("ticketing/api/v1/support-setup")]
[Tags("1. Support Infrastructure Setup (Support Role)")]
public sealed class SupportSetupController(IMediator mediator) : ControllerBase
{
    // PRODUCT SETUP
    [HttpPost("products")]
    public async Task<IActionResult> CreateProduct(CreateProductCommand command)
        => Ok(await mediator.Send(command));

    [HttpGet("products")]
    public async Task<IActionResult> GetAllProducts()
        => Ok(await mediator.Send(new GetProductsQuery()));

    [HttpPatch("products/{id}/toggle")]
    public async Task<IActionResult> ToggleProduct(Guid id)
    {
        await mediator.Send(new ToggleProductCommand(id));
        return Ok();
    }

    // CATEGORY SETUP
    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory(CreateTicketCategoryCommand command)
        => Ok(await mediator.Send(command));

    // SUBCATEGORY SETUP
    [HttpPost("subcategories")]
    public async Task<IActionResult> CreateSubCategory(CreateTicketSubCategoryCommand command)
        => Ok(await mediator.Send(command));
}
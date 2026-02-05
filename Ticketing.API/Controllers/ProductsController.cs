using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Commands.Products.CreateProduct;
using Ticketing.Application.Commands.Products.ToggleProduct;
using Ticketing.Application.Queries.Products.GetProducts;

namespace Ticketing.API.Controllers;

[Authorize(Roles = "Support")]
[ApiController]
[Route("api/v1/support/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductCommand command)
    {
        var id = await _mediator.Send(command);
        return Ok(id);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _mediator.Send(new GetProductsQuery()));
    }

    [HttpPatch("{id}/toggle")]
    public async Task<IActionResult> Toggle(Guid id)
    {
        await _mediator.Send(new ToggleProductCommand(id));
        return Ok();
    }
}

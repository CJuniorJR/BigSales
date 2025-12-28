using BigSales.Application.Products.CreateProduct;
using BigSales.Application.Products.DeleteProduct;
using BigSales.Application.Products.GetProductById;
using BigSales.Application.Products.UpdateProduct;
using BigSales.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BigSales.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ActionResult<Unit>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ActionResult<Unit>>> Create([FromBody] CreateProductRequest request)
    {
        var result = await _mediator.Send(new CreateProductCommand(request));

        return CreatedAtAction(nameof(GetById), new { id = result.Data }, result);
    }

    [HttpPatch("/update-product")]
    [ProducesResponseType(typeof(ActionResult<Unit>), StatusCodes.Status201Created)]
    public async Task<ActionResult<Unit>> Update([FromBody] UpdateProductRequest request)
    {
        var result = await _mediator.Send(new UpdateProductCommand(request));

        if (result == null) return NotFound();

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Product>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetProductByIdQuery(id));

        if (!result.Succeeded) return NotFound();

        return Ok(result);
    }

    [HttpDelete("delete-product/{id:guid}")]
    [ProducesResponseType(typeof(ActionResult<Unit>), StatusCodes.Status201Created)]
    public async Task<ActionResult<Unit>> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteProductCommand(id));

        if (!result.Succeeded) return NotFound();

        return Ok(result);
    }
}

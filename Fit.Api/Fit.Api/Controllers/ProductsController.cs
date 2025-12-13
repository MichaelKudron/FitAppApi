using Azure.Core;
using Fit.Application.Friendships.Queries.GetPendingRequests;
using Fit.Application.Products.Commands.CreateProduct;
using FIt.Application.Products.DTOs;
using FIt.Application.Products.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fit.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Ręczne tworzenie produktu przez użytkownika.
    /// </summary>
    [HttpPost]
    [Authorize] // jeśli masz auth, inaczej możesz usunąć
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        var command = new CreateProductCommand(request);
        var product = await _mediator.Send(command, ct);

        return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
    }

    /// <summary>
    /// Prosty GET po Id, przydatny do CreatedAtAction.
    /// Możesz zaimplementować później albo tymczasowo zwracać NotFound.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetProductById(Guid id, CancellationToken ct)
    {
        var product =  await _mediator.Send(new GetProductByIdQuery(id), ct);
        if(product is null)
            return NotFound();
        return Ok(product);
    }

    /// <summary>
    /// Pobiera listę wszystkich produktów.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetProducts(CancellationToken ct)
    {
        var query = new GetAllProductsQuery();
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] Fit.Application.Products.Commands.UpdateProduct.UpdateProductCommand command, CancellationToken ct)
    {
        if (id != command.Id)
        {
            return BadRequest("ID mismatch");
        }

        var result = await _mediator.Send(command, ct);
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}

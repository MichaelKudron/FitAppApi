using Fit.Application.Interfaces;
using Fit.Application.Products.Commands.AddProductServing;
using Fit.Application.Products.DTOs;
using Fit.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fit.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductServingsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IProductRepository _productRepository;
    private readonly INutritionCalculationService _nutritionCalculationService;

    public ProductServingsController(
        IMediator mediator,
        IProductRepository productRepository,
        INutritionCalculationService nutritionCalculationService)
    {
        _mediator = mediator;
        _productRepository = productRepository;
        _nutritionCalculationService = nutritionCalculationService;
    }

    /// <summary>
    /// Dodaje nową porcję (serving) do produktu
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> AddServing([FromBody] AddProductServingCommand command)
    {
        var servingId = await _mediator.Send(command);
        return Ok(servingId);
    }

    /// <summary>
    /// Pobiera wszystkie porcje dla produktu
    /// </summary>
    [HttpGet("product/{productId}")]
    public async Task<ActionResult<List<ProductServingDto>>> GetServingsForProduct(Guid productId)
    {
        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
            return NotFound($"Product with ID {productId} not found");

        var servings = product.Servings.Select(s => new ProductServingDto
        {
            Id = s.Id,
            Name = s.Name,
            AmountInBaseUnits = s.AmountInBaseUnits,
            IsDefault = s.IsDefault
        }).ToList();

        return Ok(servings);
    }

    /// <summary>
    /// Przelicza wartości odżywcze dla podanej ilości w jednostkach bazowych (gram/ml)
    /// </summary>
    [HttpGet("calculate/base/{productId}")]
    public async Task<ActionResult<NutritionCalculationDto>> CalculateForBaseAmount(
        Guid productId, 
        [FromQuery] decimal amount)
    {
        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
            return NotFound($"Product with ID {productId} not found");

        var result = _nutritionCalculationService.CalculateForBaseAmount(product, amount);
        return Ok(result);
    }

    /// <summary>
    /// Przelicza wartości odżywcze dla podanej liczby porcji
    /// </summary>
    [HttpGet("calculate/serving/{productId}/{servingId}")]
    public async Task<ActionResult<NutritionCalculationDto>> CalculateForServing(
        Guid productId,
        Guid servingId,
        [FromQuery] decimal servingCount = 1)
    {
        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
            return NotFound($"Product with ID {productId} not found");

        try
        {
            var result = _nutritionCalculationService.CalculateForServing(product, servingId, servingCount);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

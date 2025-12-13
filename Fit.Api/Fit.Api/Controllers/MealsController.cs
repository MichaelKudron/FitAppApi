using Fit.Application.Meals.Commands.CreateMeal;
using Fit.Application.Meals.Commands.DeleteMeal;
using Fit.Application.Meals.Commands.UpdateMeal;
using Fit.Application.Meals.DTOs;
using Fit.Application.Meals.Queries.GetMealById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fit.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MealsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MealsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Tworzy nowe danie z listą składników
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateMeal([FromBody] CreateMealCommand command)
    {
        var mealId = await _mediator.Send(command);
        return Ok(mealId);
    }

    /// <summary>
    /// Pobiera danie po ID z przeliczonymi wartościami odżywczymi
    /// </summary>
    [HttpGet("{mealId}")]
    public async Task<ActionResult<MealDto>> GetMealById(Guid mealId)
    {
        var query = new GetMealByIdQuery { MealId = mealId };
        var meal = await _mediator.Send(query);
        return Ok(meal);
    }

    /// <summary>
    /// Aktualizuje danie
    /// </summary>
    [HttpPut("{mealId}")]
    public async Task<ActionResult> UpdateMeal(Guid mealId, [FromBody] UpdateMealCommand command)
    {
        command.MealId = mealId;
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Usuwa danie (tylko jeśli nie jest używane w dzienniku)
    /// </summary>
    [HttpDelete("{mealId}")]
    public async Task<ActionResult> DeleteMeal(Guid mealId)
    {
        var command = new DeleteMealCommand { MealId = mealId };
        await _mediator.Send(command);
        return NoContent();
    }
}

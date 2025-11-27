using Fit.Application.Exercises.Commands.CreateExercise;
using Fit.Application.Exercises.Commands.GetExerciseByIdCommand;
using Fit.Application.Exercises.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fit.Api.Controllers;
[ApiController]
[Route("[Controller]")]
public class ExerciseController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult> Create(CreateExerciseCommand command)
    {
        await sender.Send(command);
        return Created();
    }
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<ExerciseDto>> GetExerciseById(GetExerciseByIdCommand command)
    {
        var dto = await sender.Send(command);
        if (dto is null)
            return NotFound();

        return Ok(dto);
    }
}

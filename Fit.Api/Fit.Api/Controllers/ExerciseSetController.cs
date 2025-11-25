using Fit.Application.ExerciseSets.Commands.CreateExerciseSet;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Fit.Api.Controllers;
[ApiController]
[Route("[Controller]")]
public class ExerciseSetController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult> Create(CreateExerciseSetCommand command)
    {
        await sender.Send(command);
        return Created();
    }
}

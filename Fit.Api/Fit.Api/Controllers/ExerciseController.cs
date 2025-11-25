using Fit.Application.Exercises.Commands.CreateExercise;
using MediatR;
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
}

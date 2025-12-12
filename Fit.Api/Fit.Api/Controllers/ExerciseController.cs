using Fit.Application.Exercises.Commands.CreateExercise;
using Fit.Application.Exercises.Commands.GetExerciseByIdCommand;
using Fit.Application.Exercises.DTOs;
using Fit.Application.Exercises.Queries.GetAllExercises; // Upewnij się, że masz ten using
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Fit.Application.Common;

namespace Fit.Api.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class ExerciseController(ISender sender) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<ActionResult> Create(CreateExerciseCommand command)
        {
            await sender.Send(command);
            return Created();
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<PagedResult<ExerciseDto>>> GetAll([FromQuery] GetAllExercisesQuery getAllExercisesQuery)
        {
            var result = await sender.Send(getAllExercisesQuery);
            return Ok(result);
        }


        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ExerciseDto>> GetExerciseById([FromRoute] int id)
        {
            var command = new GetExerciseByIdCommand { Id = id };
            var dto = await sender.Send(command);

            if (dto is null)
                return NotFound();

            return Ok(dto);
        }
    }
}
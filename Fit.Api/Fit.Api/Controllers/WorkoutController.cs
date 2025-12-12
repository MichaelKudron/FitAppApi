using Fit.Application.Workouts.Commands.CreateWorkout;
using Fit.Application.Workouts.DTOs;
using Fit.Application.Workouts.Queries.GetWorkouts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fit.Api.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class WorkoutController(ISender sender) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<ActionResult> Create(CreateWorkoutCommand command)
        {
          
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (Guid.TryParse(userIdString, out var userId))
            {
              
                command.UserId = userId;
            }
            else
            {
                return Unauthorized(); 
            }

            await sender.Send(command);
            return Created();
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<WorkoutDto>>> GetAll([FromQuery] GetWorkoutsQuery query)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId)) return Unauthorized();

            query.UserId = userId;
            var result = await sender.Send(query);
            return Ok(result);
        }
    }
}